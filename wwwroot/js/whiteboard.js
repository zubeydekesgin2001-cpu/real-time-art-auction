window.whiteboard = (function () {

    let canvas;
    let ctx;
    let connection;
    let drawing = false;
    let connected = false;

    let currentColor = "#000000";
    let currentSize = 3;

    function init() {
        console.log("INIT WHITEBOARD");

        canvas = document.getElementById("board");
        if (!canvas) {
            console.error("Canvas not found!");
            return;
        }

        ctx = canvas.getContext("2d");

        if (!connection) {
            connection = new signalR.HubConnectionBuilder()
                .withUrl("/drawingHub")
                .build();

            connection.start()
                .then(() => {
                    console.log("SignalR connected");
                    connected = true;
                })
                .catch(err => console.error("SignalR connection error: ", err));

            connection.on("ReceivePoint", (p) => {
                draw(p.x, p.y, p.color, p.size);
            });

            connection.on("ReceiveClear", () => {
                ctx.clearRect(0, 0, canvas.width, canvas.height);
            });

            canvas.addEventListener("mousedown", () => drawing = true);
            canvas.addEventListener("mouseup", () => drawing = false);
            canvas.addEventListener("mouseleave", () => drawing = false);

            canvas.addEventListener("mousemove", (e) => {
                if (!drawing || !connected) return;

                const rect = canvas.getBoundingClientRect();

                const x = Math.round(e.clientX - rect.left);
                const y = Math.round(e.clientY - rect.top);

                draw(x, y, currentColor, currentSize);


                connection.invoke("SendPoint", x, y, currentColor, currentSize)
                    .catch(console.error);
            });
        }
    }

    function updateSettings(color, size) {
        currentColor = color;
        currentSize = parseInt(size);
    }

    function clear() {
        if (connected) {
            connection.invoke("ClearCanvas").catch(console.error);
        }
    }

    function draw(x, y, color, size) {
        ctx.fillStyle = color;
        ctx.beginPath();
        ctx.arc(x, y, size, 0, Math.PI * 2);
        ctx.fill();
    }

    return {
        init,
        updateSettings,
        clear
    };

})();