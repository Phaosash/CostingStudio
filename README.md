<h1> Costings Studio </h1>

<p> A modern project costing and pricing management application designed to help businesses accurately calculate project costs, generate profitable selling prices and manage project financials.
Built using C#, .NET, React and TypeScript, the application aims to provide a flexible foundation for managing projects across different industries and business types. </p>

<h2>Status: Early Development</h2>

This project is actively being developed. The initial focus is on building a reliable pricing engine, establishing sound financial calculation rules and creating a well-tested domain foundation before introducing the wider application.

<h2>Project Overview</h2>

<p>Accurately pricing projects involves more than simply adding up the cost of materials or purchased components. Labour, transport, subcontractors, equipment and business overheads can all contribute to the actual cost of delivering a project.
Project Business Manager aims to centralise these calculations and provide a consistent, repeatable method of determining project costs and recommended selling prices.
The longer-term goal is to develop a flexible business management tool that can support a variety of industries, project types and business models.
Whether managing a manufacturing project, custom-built product, renovation, installation or service-based job, the underlying objective remains the same: understand the true cost of delivering a project and ensure it is priced profitably.</p>

<h2>Core Objectives</h2>
- Calculate comprehensive project costs.<br>
- Account for materials, purchasing, transport, labour and other expenses.<br>
- Allocate business overheads to individual projects.<br>
- Generate recommended selling prices based on target profit margins.<br>
- Calculate actual profit, profit margins and markup.<br>
- Support different project types and cost structures.<br>
- Maintain financial accuracy through consistent decimal-based calculations and rounding rules.<br>
- Provide a foundation for future project management and business reporting.

<h2>Technology Stack</h2>
<p>The application is being built using a modern Microsoft/.NET and React technology stack.</p>

<h3>Component	Technology</h3>
- Backend	C# / ASP.NET Core Web API<br>
- Runtime	.NET 10<br>
- Frontend	React + TypeScript<br>
- Frontend Tooling	Vite<br>
- Database	SQLite<br>
- ORM	Entity Framework Core<br>
- Unit Testing

<h3>Architectural Principles</h3>
<p>The architecture will follow a layered approach, keeping core business rules independent of the web framework, database and user interface.
This separation is intended to make the application easier to test, maintain and extend as functionality grows.</p>
Separation of concerns: Business logic, application services, infrastructure and presentation remain independently organised.<br>
Domain independence: Financial calculations should not depend on ASP.NET Core, Entity Framework or React.<br>
Testability: Core business rules should be testable without requiring a database or running web application.<br>
Financial accuracy: Monetary calculations will use C# decimal types rather than floating-point types.<br>
Extensibility: The application should accommodate different industries, project types, cost components and pricing rules without requiring fundamental architectural changes.<br>
Maintainability: The solution will be structured to support additional functionality as the application develops.<br>

<h2>Planned functionality:</h2>
Project records.<br>
Saving and retrieving calculations.<br>
Project cost breakdowns.<br>
Project status and management.<br>
Sales history.<br>
Editing and updating existing projects.<br>

<h2>Future Development</h2>
<p>Additional functionality may include:</p>
Multiple project types and configurable cost structures.<br>
GST-inclusive and GST-exclusive pricing.<br>
Flexible overhead allocation methods.<br>
Configurable labour rates.<br>
Subcontractor and equipment costs.<br>
Multiple pricing strategies.<br>
Historical pricing comparisons.<br>
Project profitability reporting.<br>
Business performance dashboards.<br>

<h2>Project Vision</h2>
<p>The long-term vision is to create a flexible project costing and business management platform that can adapt to different industries rather than being limited to a single type of business.
By establishing a reliable, reusable pricing engine first, the application will have a solid financial foundation on which more advanced project management and business functionality can be built.

Built with C#, .NET, React and TypeScript.</p>
