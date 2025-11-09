#!/usr/bin/env bash

tag="local-$(uuidgen)"

# use minikube vm docker
eval $(minikube docker-env)

echo "⏳ Building Container..."


docker build --build-arg APP_ENV=Development -t integrated-payment:${tag} .

if [ $? -eq 0 ]; then
  echo "✅ Finished Building Container"
else
  echo "❌ Build failed"
  exit 1
fi

echo "⏳ Deploying Container..."
echo -e "
⚒ Container will be deployed with tag:

    ${tag}
"

kubectl set image deployment/integrated-payment -n payment-services integrated-payment=integrated-payment:${tag} &&
kubectl rollout status deployment integrated-payment -n payment-services --timeout=5m &&

echo -e "
✨ Deployed Container with tag:

    ${tag}

ℹ To watch the logs, please run:

kubectl -n payment-services logs -f deployment/integrated-payment --all-containers=true --since=10m
"





