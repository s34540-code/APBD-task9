# Security Questions

## Why password not stored as plain text?

Password should not be saved like normal text. If database is hacked, everyone password will be seen. So we use hash to protect it.

## Why raw SHA-256 not good for password?

SHA-256 is too fast. Hacker can try many passwords very quick. So it is not safe for password storing. We use BCrypt because it is slower and more safe.

## Why we use salt?

Salt is random data added to password before hashing. It make same password different in database.

## Difference between salt and pepper?

Salt is saved in database with password hash. Pepper is secret value and not saved in database, it is in app or env file.

## Authentication vs Authorization?

Authentication means check who user is (login). Authorization means check what user can do (roles like admin/user).

## Why hiding link is not enough security?

Even if link is hidden, user can type URL manually. So we must use server check like [Authorize].

## Why "user not found" message is problem?

If system say user not found, attacker can understand which email exist. So better to show same message like "Invalid credentials".

