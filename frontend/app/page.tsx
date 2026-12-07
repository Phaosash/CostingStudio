"use client";

import { useState } from "react";

export default function Home() {
    const [projectName, setProjectName] = useState("");


  return (
      <div>
        <title> Costing Studio </title>
        <h4> Project Preview - AUD </h4>

        <label htmlFor="ProjectName">Project Name:</label>

        <input
            type="text"
            id="ProjectName"
            value={projectName}
            onChange={(e) => setProjectName(e.target.value)}
            placeholder="Please enter the project name..."
        />
      </div>
  );
}