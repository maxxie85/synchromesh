#!/usr/bin/env bash
# Prints the release notes for a version: its CHANGELOG.md section, nothing else (how to install is in the README).
# Used by the release scripts.
#
#   build/ci/release-notes.sh <version>     e.g. 0.12.0 (a leading v is dropped)
set -euo pipefail

VERSION="${1:?usage: release-notes.sh <version>}"
VERSION="${VERSION#v}"

bash "$(dirname "$0")/changelog-notes.sh" "$VERSION"
