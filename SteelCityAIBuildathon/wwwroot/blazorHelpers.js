window.blazorHelpers = {
    downloadFileFromStream: async function (fileName, contentStreamReference) {
        const arrayBuffer = await contentStreamReference.arrayBuffer();
        const blob = new Blob([arrayBuffer]);
        const url = URL.createObjectURL(blob);
        const anchorElement = document.createElement('a');
        anchorElement.href = url;
        anchorElement.download = fileName ?? '';
        anchorElement.click();
        anchorElement.remove();
        URL.revokeObjectURL(url);
    },

    sendNotification: async function (secondsDelay) {
        Notification.requestPermission().then((result) => {
            if (result === "granted") {
                navigator.serviceWorker.ready.then((registration) => {
                    setTimeout(() => {
                        registration.showNotification("Sample", {
                            body: "Sample notification",
                            icon: "/_content/SteelCityAIBuildathon.Shared/app-icon.svg",
                            badge: "/_content/SteelCityAIBuildathon.Shared/app-icon.svg"
                        })
                    }, secondsDelay * 1_000);
                });
            }
        });
    }
}
