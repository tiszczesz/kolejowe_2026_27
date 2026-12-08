import "./ServerComp.css";
import serverPng from "../assets/server.png";
import type { Server } from "../models/server";

type Props = {
  server: Server;
};

const ServerComp = (props: Props) => {
  return (
    <div
      className="server"
      style={{
        backgroundColor: props.server.isRun ? "lightgreen" : "lightgrey",
      }}
    >
      <img src={serverPng} alt="server" />
      <section>
        <h5>
          Nazwa serwera: {props.server.name} IP: {props.server.ip}
        </h5>
        <p>Opis serwera: {props.server.description}</p>
      </section>
    </div>
  );
};

export default ServerComp;
