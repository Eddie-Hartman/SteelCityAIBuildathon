const heldLocks = new Set();

export async function acquireDatabaseLock(filename) {
    if (heldLocks.has(filename)) return true;
    if (!navigator.locks) throw new Error("This browser does not support database locking. Use a current browser in a secure context (HTTPS or localhost).");
    return new Promise((resolve, reject) => {
        navigator.locks.request(`steelcityaibuildathon:${filename}`, { ifAvailable: true }, async lock => {
            if (!lock) { resolve(false); return; }
            heldLocks.add(filename);
            resolve(true);
            // The browser releases this lock automatically when the page closes.
            await new Promise(() => {});
        }).catch(reject);
    });
}
