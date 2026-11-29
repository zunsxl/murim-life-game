#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPO_ROOT="$(cd "${SCRIPT_DIR}/.." && pwd)"
cd "${REPO_ROOT}"

usage() {
  cat <<'EOF'
Usage: tools/verify-all.sh [--suite <core|engine|art|build>] [--filter <expr>] [--self-test]
EOF
}

scrub_output() {
  sed -E \
    -e 's#[A-Za-z]:[/\\][^[:space:]"'"'"'<>|]+#<path>#g' \
    -e 's#/mnt/[a-zA-Z]/[^[:space:]"'"'"'<>|]+#<path>#g' \
    -e 's#/(Users|home)/[^[:space:]"'"'"'<>|]+#<path>#g' \
    -e 's#(^|[[:space:]"'"'"'(=])/(tmp|var|opt|usr|etc|lib|bin)/[^[:space:]"'"'"'<>|]+#\1<path>#g' \
    -e 's#(^|[[:space:]"'"'"'(=])/[a-zA-Z]/[^[:space:]"'"'"'<>|]+#\1<path>#g'
}

emit() {
  printf '%s\n' "$*" | scrub_output
}

emit_err() {
  printf '%s\n' "$*" | scrub_output >&2
}

get_git_sha() {
  if git rev-parse HEAD >/dev/null 2>&1; then
    git rev-parse HEAD
    return 0
  fi

  # In WSL2, Linux git cannot follow Windows gitdir worktree paths; fall back to Windows git.exe or .git parsing.
  local win_git="/mnt/c/Program Files/Git/cmd/git.exe"
  if grep -qiE "microsoft|wsl" /proc/version 2>/dev/null && [ -f "${win_git}" ]; then
    local sha
    if sha="$("${win_git}" rev-parse HEAD 2>/dev/null | tr -d '\r')" && [ -n "${sha}" ]; then
      printf '%s' "${sha}"
      return 0
    fi
  fi

  printf 'unknown'
}

resolve_dotnet() {
  if ! command -v dotnet >/dev/null 2>&1; then
    emit_err "ERROR: dotnet CLI is unavailable on PATH"
    exit 2
  fi

  local candidate
  candidate="$(command -v dotnet)"

  # In WSL2, /usr/bin/dotnet may be an older Linux SDK while Windows hosts .NET 10.
  if [ "${candidate}" = "/usr/bin/dotnet" ] && grep -qiE "microsoft|wsl" /proc/version 2>/dev/null; then
    local win_dotnet="/mnt/c/Program Files/dotnet/dotnet.exe"
    if [ -f "${win_dotnet}" ] && ! dotnet --version >/dev/null 2>&1; then
      DOTNET_BIN="${win_dotnet}"
      return 0
    fi
  fi

  DOTNET_BIN="${candidate}"
}

resolve_unity() {
  local raw="${UNITY_EDITOR_PATH:-}"
  if [ -z "${raw}" ]; then
    emit_err "ERROR: UNITY_EDITOR_PATH is not set"
    exit 2
  fi

  local resolved=""
  if [ -f "${raw}" ] && [ -x "${raw}" ]; then
    resolved="${raw}"
  elif [ -f "${raw}" ]; then
    resolved="${raw}"
  elif [[ "${raw}" != */* && "${raw}" != *\\* ]] && command -v "${raw}" >/dev/null 2>&1; then
    resolved="$(command -v "${raw}")"
  elif command -v wslpath >/dev/null 2>&1; then
    local wsl_conv
    if wsl_conv="$(wslpath -u "${raw}" 2>/dev/null)" && [ -f "${wsl_conv}" ]; then
      resolved="${wsl_conv}"
    fi
  elif command -v cygpath >/dev/null 2>&1; then
    local cyg_conv
    if cyg_conv="$(cygpath -u "${raw}" 2>/dev/null)" && [ -f "${cyg_conv}" ]; then
      resolved="${cyg_conv}"
    fi
  fi

  if [ -z "${resolved}" ]; then
    emit_err "ERROR: UNITY_EDITOR_PATH points to an unavailable executable"
    exit 2
  fi

  UNITY_BIN="${resolved}"
  UNITY_IS_WIN_EXE=0
  if [[ "${UNITY_BIN}" == *.exe ]]; then
    UNITY_IS_WIN_EXE=1
  fi
}

to_unity_path() {
  local rel="$1"
  if [ "${UNITY_IS_WIN_EXE}" -eq 1 ] && command -v wslpath >/dev/null 2>&1; then
    if [ "${rel}" = "." ]; then
      wslpath -w "${REPO_ROOT}"
    else
      wslpath -w "${REPO_ROOT}/${rel}"
    fi
  elif [ "${UNITY_IS_WIN_EXE}" -eq 1 ] && command -v cygpath >/dev/null 2>&1; then
    if [ "${rel}" = "." ]; then
      cygpath -m "${REPO_ROOT}"
    else
      cygpath -m "${REPO_ROOT}/${rel}"
    fi
  else
    printf '%s' "${rel}"
  fi
}

has_cs_files() {
  local dir="$1"
  local prune_sub="${2:-}"
  if [ ! -d "${dir}" ]; then
    return 1
  fi
  if [ -n "${prune_sub}" ] && [ -d "${prune_sub}" ]; then
    find "${dir}" -path "${prune_sub}" -prune -o -type f -name '*.cs' -print -quit | grep -q .
  else
    find "${dir}" -type f -name '*.cs' -print -quit | grep -q .
  fi
}

has_core_tests() {
  if [ ! -d "tests/Core" ]; then
    return 1
  fi
  find "tests/Core" \( -path "tests/Core/bin" -o -path "tests/Core/obj" \) -prune -o -type f -name '*.cs' -print -quit | grep -q .
}

run_dotnet_cmd() {
  local out_file="artifacts/verify/dotnet-stdout.log"
  mkdir -p "artifacts/verify"
  local rc=0
  if "${DOTNET_BIN}" "$@" >"${out_file}" 2>&1; then
    rc=0
  else
    rc=$?
  fi
  scrub_output < "${out_file}"
  return "${rc}"
}

run_unity_tests() {
  local platform="$1"
  local use_nographics="$2"
  local category="$3"
  local filter="$4"
  local results_rel="$5"
  local log_rel="$6"

  mkdir -p "$(dirname "${results_rel}")" "$(dirname "${log_rel}")"

  local project_arg
  local results_arg
  local log_arg
  project_arg="$(to_unity_path ".")"
  results_arg="$(to_unity_path "${results_rel}")"
  log_arg="$(to_unity_path "${log_rel}")"

  local -a args
  args=(-batchmode)
  if [ "${use_nographics}" = "1" ]; then
    args+=(-nographics)
  fi
  args+=(-projectPath "${project_arg}" -runTests -testPlatform "${platform}")
  if [ -n "${category}" ]; then
    args+=(-testCategory "${category}")
  fi
  if [ -n "${filter}" ]; then
    args+=(-testFilter "${filter}")
  fi
  args+=(-testResults "${results_arg}" -logFile "${log_arg}")

  local out_file="artifacts/verify/unity-stdout.log"
  local rc=0
  if "${UNITY_BIN}" "${args[@]}" >"${out_file}" 2>&1; then
    rc=0
  else
    rc=$?
  fi
  if [ -s "${out_file}" ]; then
    scrub_output < "${out_file}"
  fi
  if [ "${rc}" -ne 0 ] && [ -f "${log_rel}" ]; then
    emit_err "Unity test run failed (exit ${rc}); tail of ${log_rel}:"
    tail -n 30 "${log_rel}" | scrub_output >&2
  fi
  return "${rc}"
}

record_evidence() {
  local sha="$1"
  local suite="$2"
  local status="$3"
  mkdir -p "artifacts/verify"
  local short_sha="${sha:0:12}"
  local out_json="artifacts/verify/verify-${suite}-${short_sha}.json"
  cat > "${out_json}" <<EOF
{
  "sha": "${sha}",
  "suite": "${suite}",
  "status": "${status}"
}
EOF
  emit "VERIFY: sha=${sha} suite=${suite} status=${status} evidence=${out_json}"
}

run_suite_core() {
  local sha="$1"
  local filter="$2"
  resolve_dotnet
  if ! has_core_tests; then
    record_evidence "${sha}" "core" "SKIP"
    return 0
  fi

  local -a args
  args=(test "tests/Core/Murim.Core.Tests.csproj" -c Release -p:RestoreLockedMode=true)
  if [ -n "${filter}" ]; then
    args+=(--filter "${filter}")
  fi
  emit "RUN: core -> dotnet test tests/Core/Murim.Core.Tests.csproj"
  run_dotnet_cmd "${args[@]}"
  record_evidence "${sha}" "core" "PASS"
}

run_suite_engine() {
  local sha="$1"
  local filter="$2"
  resolve_unity
  if ! has_cs_files "Assets/Tests/Engine" "Assets/Tests/Engine/Art"; then
    record_evidence "${sha}" "engine" "SKIP"
    return 0
  fi

  emit "RUN: engine -> Unity PlayMode (graphics enabled)"
  run_unity_tests "PlayMode" "0" "" "${filter}" \
    "artifacts/verify/engine-playmode-results.xml" \
    "artifacts/verify/engine-playmode.log"
  record_evidence "${sha}" "engine" "PASS"
}

run_suite_art() {
  local sha="$1"
  local filter="$2"
  resolve_unity
  local has_edit=0
  local has_play=0
  if has_cs_files "Assets/Tests/Editor/Art"; then
    has_edit=1
  fi
  if has_cs_files "Assets/Tests/Engine/Art"; then
    has_play=1
  fi

  if [ "${has_edit}" -eq 0 ] && [ "${has_play}" -eq 0 ]; then
    record_evidence "${sha}" "art" "SKIP"
    return 0
  fi

  if [ "${has_edit}" -eq 1 ]; then
    emit "RUN: art (EditMode) -> Unity EditMode -testCategory Art"
    run_unity_tests "EditMode" "1" "Art" "${filter}" \
      "artifacts/verify/art-editmode-results.xml" \
      "artifacts/verify/art-editmode.log"
  fi
  if [ "${has_play}" -eq 1 ]; then
    emit "RUN: art (PlayMode) -> Unity PlayMode -testCategory Art (graphics enabled)"
    run_unity_tests "PlayMode" "0" "Art" "${filter}" \
      "artifacts/verify/art-playmode-results.xml" \
      "artifacts/verify/art-playmode.log"
  fi
  record_evidence "${sha}" "art" "PASS"
}

run_suite_build() {
  local sha="$1"
  local filter="$2"
  resolve_unity
  if ! has_cs_files "Assets/Tests/Editor/Build"; then
    record_evidence "${sha}" "build" "SKIP"
    return 0
  fi

  emit "RUN: build -> Unity EditMode -testCategory Build"
  run_unity_tests "EditMode" "1" "Build" "${filter}" \
    "artifacts/verify/build-editmode-results.xml" \
    "artifacts/verify/build-editmode.log"
  record_evidence "${sha}" "build" "PASS"
}

assert_no_abs_paths() {
  local text_file="$1"
  if grep -qE '([A-Za-z]:[/\\]|/(Users|home|mnt|tmp|var|opt)/|(^|[[:space:]"'"'"'(])/[a-zA-Z]/)' "${text_file}"; then
    emit_err "SELF-TEST FAIL: absolute path found in output"
    return 1
  fi
}

_self_test_tmp_root=""

cleanup_self_test_tmp() {
  if [ -n "${_self_test_tmp_root}" ]; then
    rm -rf "${_self_test_tmp_root}"
    _self_test_tmp_root=""
  fi
}

run_self_test() {
  _self_test_tmp_root="$(mktemp -d)"
  trap cleanup_self_test_tmp EXIT RETURN
  local tmp_root="${_self_test_tmp_root}"

  local fake_repo="${tmp_root}/repo"
  local mock_bin="${tmp_root}/bin"
  local no_dotnet_bin="${tmp_root}/no-dotnet-bin"
  local log_file="${tmp_root}/mock-invocations.log"
  local out_file="${tmp_root}/selftest-out.log"

  mkdir -p "${fake_repo}/tools" \
    "${fake_repo}/tests/Core" \
    "${fake_repo}/Assets/Tests/Engine" \
    "${fake_repo}/Assets/Tests/Editor/Art" \
    "${fake_repo}/Assets/Tests/Engine/Art" \
    "${fake_repo}/Assets/Tests/Editor/Build" \
    "${mock_bin}" "${no_dotnet_bin}"

  cp "${REPO_ROOT}/tools/verify-all.sh" "${fake_repo}/tools/verify-all.sh"
  chmod +x "${fake_repo}/tools/verify-all.sh"

  printf '// dummy\n' > "${fake_repo}/tests/Core/DummyTests.cs"
  printf '// dummy\n' > "${fake_repo}/Assets/Tests/Engine/DummyTests.cs"
  printf '// dummy\n' > "${fake_repo}/Assets/Tests/Editor/Art/DummyTests.cs"
  printf '// dummy\n' > "${fake_repo}/Assets/Tests/Engine/Art/DummyTests.cs"
  printf '// dummy\n' > "${fake_repo}/Assets/Tests/Editor/Build/DummyTests.cs"

  cat > "${mock_bin}/dotnet" <<'EOF'
#!/usr/bin/env bash
printf 'dotnet %s\n' "$*" >> "${MOCK_LOG}"
if [ "${MOCK_FAIL:-0}" = "1" ]; then
  exit 1
fi
EOF
  cat > "${mock_bin}/mock-unity" <<'EOF'
#!/usr/bin/env bash
printf 'unity %s\n' "$*" >> "${MOCK_LOG}"
if [ "${MOCK_FAIL:-0}" = "1" ]; then
  exit 1
fi
EOF
  chmod +x "${mock_bin}/dotnet" "${mock_bin}/mock-unity"

  local no_dotnet_path=""
  if command -v dotnet >/dev/null 2>&1; then
    local dotnet_dir
    dotnet_dir="$(dirname "$(command -v dotnet)")"
    if [ "${dotnet_dir}" != "/usr/bin" ] && [ "${dotnet_dir}" != "/bin" ]; then
      no_dotnet_path="$(printf '%s' "${PATH}" | tr ':' '\n' | grep -vxF "${dotnet_dir}" | paste -sd ':' -)"
    fi
  fi
  if [ -z "${no_dotnet_path}" ]; then
    for tool in bash sh find grep sed mkdir cat rm git dirname basename tail tr paste; do
      local tool_path
      if tool_path="$(command -v "${tool}" 2>/dev/null)" && [ -e "${tool_path}" ]; then
        ln -sf "${tool_path}" "${no_dotnet_bin}/${tool}" 2>/dev/null || cp "${tool_path}" "${no_dotnet_bin}/${tool}"
      fi
    done
    no_dotnet_path="${no_dotnet_bin}"
  fi

  : > "${out_file}"
  local runner="${fake_repo}/tools/verify-all.sh"

  # 1. Dispatch & filter forwarding for all 4 suites
  : > "${log_file}"
  MOCK_LOG="${log_file}" PATH="${mock_bin}:${PATH}" UNITY_EDITOR_PATH="${mock_bin}/mock-unity" \
    bash "${runner}" --suite core --filter "T-CORE-01" >>"${out_file}" 2>&1
  grep -qE '^dotnet test tests/Core/Murim\.Core\.Tests\.csproj .*-p:RestoreLockedMode=true .*--filter T-CORE-01' "${log_file}"
  if grep -q -- '--locked-mode' "${log_file}"; then
    emit_err "SELF-TEST FAIL: core suite must not pass --locked-mode directly to dotnet test"
    return 1
  fi

  : > "${log_file}"
  MOCK_LOG="${log_file}" PATH="${mock_bin}:${PATH}" UNITY_EDITOR_PATH="${mock_bin}/mock-unity" \
    bash "${runner}" --suite engine --filter "T-ENG-01" >>"${out_file}" 2>&1
  grep -qE '^unity .*-testPlatform PlayMode .*-testFilter T-ENG-01' "${log_file}"
  if grep -q -- '-nographics' "${log_file}"; then
    emit_err "SELF-TEST FAIL: engine suite must not pass -nographics"
    return 1
  fi

  : > "${log_file}"
  MOCK_LOG="${log_file}" PATH="${mock_bin}:${PATH}" UNITY_EDITOR_PATH="${mock_bin}/mock-unity" \
    bash "${runner}" --suite art --filter "T-ART-01" >>"${out_file}" 2>&1
  grep -qE '^unity .*-nographics .*-testPlatform EditMode -testCategory Art -testFilter T-ART-01' "${log_file}"
  grep -qE '^unity -batchmode -projectPath .*-testPlatform PlayMode -testCategory Art -testFilter T-ART-01' "${log_file}"
  if grep -E '^unity .*-testPlatform PlayMode' "${log_file}" | grep -q -- '-nographics'; then
    emit_err "SELF-TEST FAIL: art PlayMode must not pass -nographics"
    return 1
  fi

  : > "${log_file}"
  MOCK_LOG="${log_file}" PATH="${mock_bin}:${PATH}" UNITY_EDITOR_PATH="${mock_bin}/mock-unity" \
    bash "${runner}" --suite build --filter "T-BLD-01" >>"${out_file}" 2>&1
  grep -qE '^unity .*-nographics .*-testPlatform EditMode -testCategory Build -testFilter T-BLD-01' "${log_file}"

  # 2. Failing suite returns non-zero
  local rc=0
  if MOCK_FAIL=1 MOCK_LOG="${log_file}" PATH="${mock_bin}:${PATH}" UNITY_EDITOR_PATH="${mock_bin}/mock-unity" \
    bash "${runner}" --suite build >>"${out_file}" 2>&1; then
    emit_err "SELF-TEST FAIL: failing build suite returned 0"
    return 1
  fi

  # 3. Missing Unity returns exit 2
  rc=0
  if PATH="${mock_bin}:${PATH}" UNITY_EDITOR_PATH="${tmp_root}/missing-unity" \
    bash "${runner}" --suite build >>"${out_file}" 2>&1; then
    rc=0
  else
    rc=$?
  fi
  if [ "${rc}" -ne 2 ]; then
    emit_err "SELF-TEST FAIL: missing Unity returned ${rc}, expected 2"
    return 1
  fi

  # 4. Missing dotnet returns exit 2
  rc=0
  if PATH="${no_dotnet_path}" UNITY_EDITOR_PATH="${mock_bin}/mock-unity" \
    bash "${runner}" --suite core >>"${out_file}" 2>&1; then
    rc=0
  else
    rc=$?
  fi
  if [ "${rc}" -ne 2 ]; then
    emit_err "SELF-TEST FAIL: missing dotnet returned ${rc}, expected 2"
    return 1
  fi

  # 5. Unknown suite rejected
  if PATH="${mock_bin}:${PATH}" UNITY_EDITOR_PATH="${mock_bin}/mock-unity" \
    bash "${runner}" --suite bogus >>"${out_file}" 2>&1; then
    emit_err "SELF-TEST FAIL: unknown suite was accepted"
    return 1
  fi

  # 6. Empty suite skips cleanly
  rm -f "${fake_repo}/Assets/Tests/Engine/DummyTests.cs"
  : > "${log_file}"
  MOCK_LOG="${log_file}" PATH="${mock_bin}:${PATH}" UNITY_EDITOR_PATH="${mock_bin}/mock-unity" \
    bash "${runner}" --suite engine >>"${out_file}" 2>&1
  if [ -s "${log_file}" ]; then
    emit_err "SELF-TEST FAIL: empty engine suite invoked Unity"
    return 1
  fi

  # 7. Zero absolute paths in output
  assert_no_abs_paths "${out_file}"

  local sha
  sha="$(get_git_sha)"
  emit "SELF-TEST PASS: sha=${sha} all checks passed"
  cleanup_self_test_tmp
  trap - EXIT RETURN
}

main() {
  local suite=""
  local filter=""
  local self_test=0

  while [ "$#" -gt 0 ]; do
    case "$1" in
      --suite)
        if [ "$#" -lt 2 ]; then
          emit_err "ERROR: --suite requires an argument"
          exit 1
        fi
        suite="$2"
        shift 2
        ;;
      --filter)
        if [ "$#" -lt 2 ]; then
          emit_err "ERROR: --filter requires an argument"
          exit 1
        fi
        filter="$2"
        shift 2
        ;;
      --self-test)
        self_test=1
        shift
        ;;
      -h|--help)
        usage
        exit 0
        ;;
      *)
        emit_err "ERROR: unknown argument: $1"
        exit 1
        ;;
    esac
  done

  if [ "${self_test}" -eq 1 ]; then
    run_self_test
    exit 0
  fi

  local sha
  sha="$(get_git_sha)"

  if [ -n "${suite}" ]; then
    case "${suite}" in
      core)
        run_suite_core "${sha}" "${filter}"
        ;;
      engine)
        run_suite_engine "${sha}" "${filter}"
        ;;
      art)
        run_suite_art "${sha}" "${filter}"
        ;;
      build)
        run_suite_build "${sha}" "${filter}"
        ;;
      *)
        emit_err "ERROR: unknown suite '${suite}' (expected core, engine, art, or build)"
        exit 1
        ;;
    esac
    exit 0
  fi

  # Full run: verify both tools upfront
  resolve_dotnet
  resolve_unity

  run_suite_core "${sha}" "${filter}"
  run_suite_engine "${sha}" "${filter}"
  run_suite_art "${sha}" "${filter}"
  run_suite_build "${sha}" "${filter}"
}

main "$@"
