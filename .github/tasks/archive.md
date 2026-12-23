# Latest completed task

- Made the CodeQL and artifact-retention workflows manual.
- Kept the artifacts from the latest successful packaging run of each workflow;
  older completed runs of that workflow are cleaned up without changing GitHub
  Release assets. Different workflows can retain different product versions.
- Checked workflow YAML and the cleanup script syntax without running CI.
