class SyncfusionGantt {
    constructor(config) {
        this.config = config;
        this.gantt = null;
        this.init();
    }

    init() {
        this.loadInitialData();
    }

    async loadInitialData() {
        try {
            const formData = new FormData();
            formData.append('projectUid', this.config.projectUid || '');
            formData.append('version', this.config.versionUid || '');

            const response = await fetch(this.config.urls.getTasks, {
                method: 'POST',
                body: formData
            });

            if (!response.ok) throw new Error('Failed to fetch tasks');
            
            const data = await response.json();
            this.renderGantt(data);
        } catch (error) {
            console.error('SyncfusionGantt Init Error:', error);
            // Placeholder for UI feedback to keep user informed of network failures
        }
    }

    renderGantt(data) {
        const { tasks, resources } = data;

        this.gantt = new ej.gantt.Gantt({
            dataSource: tasks,
            resources: resources,
            height: 'calc(100vh - 100px)',
            allowResizing: true,
            allowSorting: true,
            allowFiltering: true,
            enableVirtualization: true,
            highlightWeekends: true,
            renderBaseline: true,
            enableCriticalPath: true,
            
            taskFields: {
                id: 'taskID',
                name: 'displayName',
                startDate: 'startDateTime',
                endDate: 'endDateTime',
                duration: 'duration',
                progress: 'progress',
                dependency: 'predecessor',
                parentID: 'parentTaskID',
                resourceInfo: 'resourceIDs',
                baselineStartDate: 'baselineStartDate',
                baselineEndDate: 'baselineEndDate'
            },

            editSettings: {
                allowAdding: true,
                allowEditing: true,
                allowDeleting: true,
                allowTaskbarEditing: true,
                showDeleteConfirmDialog: true,
                mode: 'Dialog'
            },

            toolbar: [
                'Add', 'Edit', 'Delete', 'Update', 'Cancel', 
                'ExpandAll', 'CollapseAll', 'Search', 'ExcelExport', 'PdfExport'
            ],

            columns: [
                { field: 'taskID', headerText: 'ID', width: 80 },
                { field: 'displayName', headerText: 'Task Name', width: 250, clipMode: 'EllipsisWithTooltip' },
                { field: 'health', headerText: 'Status', width: 100, template: '#statusTemplate', textAlign: 'Center' },
                { field: 'startDateTime', headerText: 'Start Date', width: 150, format: 'dd/MM/yyyy' },
                { field: 'endDateTime', headerText: 'End Date', width: 150, format: 'dd/MM/yyyy' },
                { field: 'progress', headerText: 'Progress', width: 100, format: 'P0' },
                { field: 'resourceIDs', headerText: 'Resources', width: 150 }
            ],

            labelSettings: {
                leftLabel: 'displayName',
                rightLabel: 'resources'
            },

            actionComplete: (args) => this.handleActionComplete(args),
            
            // Enhances grid readability for large project datasets
            gridLines: 'Both',
            showColumnMenu: true,
            rowHeight: 40,
            taskbarHeight: 30
        });

        this.gantt.appendTo(this.config.containerId);
    }

    async handleActionComplete(args) {
        if (args.requestType === 'save' || args.requestType === 'add') {
            await this.saveTask(args.data);
        } else if (args.requestType === 'delete') {
            await this.deleteTasks(args.data.map(d => d.uid));
        }
    }

    async saveTask(taskData) {
        try {
            const response = await fetch(this.config.urls.saveTask, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(taskData)
            });
            if (!response.ok) throw new Error('Save failed');
        } catch (error) {
            console.error('Save Error:', error);
        }
    }

    async deleteTasks(uids) {
        try {
            const response = await fetch(this.config.urls.deleteTasks, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(uids)
            });
            if (!response.ok) throw new Error('Delete failed');
        } catch (error) {
            console.error('Delete Error:', error);
        }
    }
}

// Allows initialization from global scope (e.g., Razor views)
window.SyncfusionGantt = SyncfusionGantt;
