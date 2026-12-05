# Validation

## Runnable public sample

The included xUnit suite covers inclusive beach periods, reference tariffs, price validation, customer membership, protected removal, explicit season closure, shore-bed input and payment-payer rules. It also covers sports-booking validation and the difference between adjacent time intervals and inclusive dates.

Local verification on 5 December 2026: locked restore succeeded; **30 test cases passed, zero failed and zero skipped**; the console example ran successfully. The example calculated EUR 257.00 for the illustrative ten-day assignment and demonstrated both overlap conventions and preservation of membership after a rejected change.

After publication, [the first public GitHub Actions run](https://github.com/tanfani94/bagni-arzilla-portfolio/actions/runs/47566510207) completed successfully on 5 December 2026. It independently restored the locked dependencies, ran the tests and executed the console example on Ubuntu.

Run the same restore, test and console commands shown in the [README](../README.md). The workflow in `.github/workflows/verify.yml` builds the sample and runs its tests with a pinned SDK and locked dependencies. It has no deployment step or secrets.

The sample contains no web server or database. Passing these tests cannot establish concurrency, authorization or persistence correctness for the complete application. No coverage percentage or performance benchmark is claimed.

## Checks on the complete application

As of 5 December 2026, the application maintenance increment passed 360 C# test cases and 13 JavaScript tests, along with formatting checks, Release publication and GitHub Actions checks. Those are historical results from the complete private application, not the number of runnable tests in this repository.

An isolated recovery test verified a consistent PostgreSQL backup across 33 tables. The application was then updated without a schema migration or database restore. A read-only post-release comparison matched the pre-release snapshot. Detailed reports and all backup material remain private.

## Limits

The system is used by operators, and further operational validation is ongoing. Real-world concurrency, load, touch-device, retention and cloud recovery scenarios still require additional verification. The historical UI screenshot illustrates the full application; it is not produced by running the console sample.
