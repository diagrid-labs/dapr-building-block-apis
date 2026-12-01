#!/bin/bash
set -euo pipefail

# Install the Dapr CLI 1.19.1, then start clean with the 1.19.2 runtime.
wget -q https://raw.githubusercontent.com/dapr/cli/master/install/install.sh -O - | /bin/bash -s 1.19.1
dapr uninstall --all || true
dapr init --runtime-version 1.19.2
dapr --version

# required for demo to send ctrl+c to terminal
sudo apt update
sudo apt -y install xdotool

#docker pull postgres:latest
#docker rm --force /postgres
#docker run --name postgres -e POSTGRES_PASSWORD=postgres123 -d -p 5432:5432 postgres
