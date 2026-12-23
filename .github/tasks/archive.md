# Latest completed task

- Made CodeQL manual and removed the obsolete artifact-retention workflow.
- Kept the artifacts from the latest successful packaging run of each workflow;
  older completed runs of that workflow are cleaned up without changing GitHub
  Release assets. Different workflows can retain different product versions.
- Checked workflow YAML and the cleanup script syntax without running CI.
