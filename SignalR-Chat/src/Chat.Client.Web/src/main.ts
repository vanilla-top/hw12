import * as signalR from "@microsoft/signalr";

const list = document.getElementById("messages") as HTMLUListElement;
const userInput = document.getElementById("user") as HTMLInputElement;
const textInput = document.getElementById("text") as HTMLInputElement;
const sendBtn = document.getElementById("send") as HTMLButtonElement;

const status = document.createElement("div");
document.body.prepend(status);

const connection = new signalR.HubConnectionBuilder()
  .withUrl("http://localhost:5000/chat")
  .withAutomaticReconnect()
  .build();

connection.on("Receive", (user: string, message: string) => {
  const li = document.createElement("li");
  li.textContent = `${user}: ${message}`;
  list.appendChild(li);
});

connection.on("ReceiveSystem", (message: string) => {
  const li = document.createElement("li");
  li.textContent = `[система] ${message}`;
  list.appendChild(li);
});

connection.onreconnecting((error) => {
  status.textContent = "Переподключение...";
});

connection.onreconnected((connectionId) => {
  status.textContent = `Подключено (${connectionId})`;
});

connection.onclose(() => {
  status.textContent = "Соединение закрыто";
});

sendBtn.addEventListener("click", async () => {
  await connection.invoke("Send", userInput.value, textInput.value);
  textInput.value = "";
});

textInput.addEventListener("keydown", async (e) => {
  if (e.key === "Enter") {
    await connection.invoke("Send", userInput.value, textInput.value);
    textInput.value = "";
  }
});

async function start() {
  try {
    await connection.start();
    status.textContent = "Подключено";
  } catch (err) {
    status.textContent = "Ошибка подключения: " + err;
  }
}

start();