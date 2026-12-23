# GitHub Actions

Workflows run manually. After a successful packaging run, each of the quality,
release, and Store workflows keeps that run's Actions artifacts and deletes
artifacts from older completed runs of the same workflow. Each workflow is
independent, so artifacts from different workflows can represent different
product versions. Artifacts remain subject to their configured expiration.
GitHub Release assets are not changed.
