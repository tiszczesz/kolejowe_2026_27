import "./ServerComp.css";
import serverPng from "../assets/server.png";
import type { Server } from "../models/server";

type Props = {
  server: Server;
};

const ServerComp = ({server}: Props) => {
  return (
    <div
      className="server"
      style={{
        backgroundColor: server.isRun ? "lightgreen" : "lightgrey",
      }}
    >
      <section>
        <img src={serverPng} alt="server" />
      </section>
      <section>
        <h5>Nazwa serwera: {server.name}</h5>
        <div>IP: {server.ip}</div>
        <p>Opis serwera: {server.description}</p>
      </section>
    </div>
  );
};

export default ServerComp;
