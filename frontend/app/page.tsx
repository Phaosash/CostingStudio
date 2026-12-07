"use client";

import { useState } from "react";

export default function Home() {
    const [value, setValue] = useState(50);

    return (
      <main>
          <div className="center-container">
              <h1> Costing Studio </h1>
              <p> Project Preview - AUD </p>

              <h3> Project Name </h3>
              <input type="text" placeholder="Enter Project Name" className="input-field" />

              {/*   Expenses Section        */}
              <h3> Project Expenses </h3>
              <div className="expense-container">
                  <div className="left-side">
                      <label htmlFor="expense">Purchase Price ($)</label><br></br>
                      <input type="number" id="expense" name="expense" className="input-field" step="0.01" min="0" /><br></br><br></br>

                      <label htmlFor="expense">Transport ($)</label><br></br>
                      <input type="number" id="expense" name="expense" className="input-field" step="0.01" min="0" /><br></br><br></br>

                      <label htmlFor="expense">Hourly Rate ($)</label><br></br>
                      <input type="number" id="expense" name="expense" className="input-field" step="0.01" min="0" />
                  </div>

                  <div className="right-side">
                      <label htmlFor="expense">Materials ($)</label><br></br>
                      <input type="number" id="expense" name="expense" className="input-field" step="0.01" min="0" /><br></br><br></br>

                      <label htmlFor="expense">Labour Hours</label><br></br>
                      <input type="number" id="expense" name="expense" className="input-field" step="0.01" min="0" /><br></br><br></br>

                      <label htmlFor="expense">Overheads</label><br></br>
                      <input type="number" id="expense" name="expense" className="input-field" step="0.01" min="0" />
                  </div>
                </div>

                {/*     Profit section      */}
                <div className="slider-container">
                    <h3> Desired Profit Margin: {value}</h3>
                    <input
                        type="range"
                        min="1"
                        max="100"
                        step="1"
                        value={value}
                        onChange={(e) => setValue(Number(e.target.value))}
                    />
                </div>

                {/*     Asking Price Section        */}
                <div className="slider-container">
                    <h3> Asking Price ($)</h3>
                    <input type="number" id="expense" name="expense" className="input-field" step="0.01" min="0" />
                </div>
          </div>
      </main>
  );
}