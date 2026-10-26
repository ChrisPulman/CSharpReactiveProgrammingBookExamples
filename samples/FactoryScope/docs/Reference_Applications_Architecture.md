# Reference Applications Architecture

## Overview

The book uses two primary reference applications so the same concepts can recur in realistic contexts.

### 1. FactoryScope.Edge
Purpose:
- connect to device or PLC sources
- normalize raw values into typed domain messages
- publish or expose health, freshness, and telemetry
- act as the system's acquisition and transport boundary

Responsibilities:
- protocol/client integration
- polling or observation scheduling
- retry and reconnect behavior
- message publication
- stale-state detection
- structured diagnostics

### 2. FactoryScope.Dashboard.Wpf
Purpose:
- present operator-facing state
- show device health, freshness, alarms, and trends
- manage navigation and user workflows with ReactiveUI
- project current truth using DynamicData-backed collections

Responsibilities:
- shell and routing
- view activation and disposal
- command gating
- derived state projection
- dashboard and alarm panels

### 3. FactoryScope.Simulator
Purpose:
- provide reproducible telemetry without hardware
- support tests, screenshots, exercises, and demonstrations

## Layered structure

### Domain
Contains:
- records and value objects
- alarm models
- telemetry snapshots
- freshness and health concepts
- interfaces that do not depend on UI or transport frameworks

### Application
Contains:
- ReactiveUI view models
- application-facing service interfaces
- mapping from domain state into screen state
- command workflows

### Infrastructure
Contains:
- simulators
- transport adapters
- time providers
- command publication and logging implementations

### Hosts
- Edge hosts acquisition workflows
- Dashboard hosts UI composition
- Simulator hosts test data generation

## Design principle

Transport libraries and protocol details should remain at the infrastructure and edge boundary.
The rest of the application should speak in terms of domain state such as DeviceTelemetry, DeviceHealth, and AlarmRecord.
