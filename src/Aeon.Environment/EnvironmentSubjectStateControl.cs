using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using Bonsai.Design;

namespace Aeon.Environment
{
    /// <summary>
    /// Represents a control for displaying and editing the list of subjects in an environment.
    /// </summary>
    public partial class EnvironmentSubjectStateControl : UserControl
    {
        readonly ColumnHeader idHeader;
        readonly IServiceProvider serviceProvider;
        readonly ITypeVisualizerContext visualizerContext;
        RemoveState removeState;
        AddState addState;
        ViewState viewState;

        /// <summary>
        /// Initializes a new instance of the <see cref="EnvironmentSubjectStateControl"/> class
        /// with the specified subject state operator and service provider.
        /// </summary>
        /// <param name="source">
        /// The operator that emits the subject events entered in the control.
        /// </param>
        /// <param name="provider">
        /// The service provider used by the editor of subject properties.
        /// </param>
        public EnvironmentSubjectStateControl(EnvironmentSubjectState source, IServiceProvider provider)
        {
            Source = source ?? throw new ArgumentNullException(nameof(source));
            serviceProvider = provider ?? throw new ArgumentNullException(nameof(provider));
            visualizerContext = (ITypeVisualizerContext)serviceProvider.GetService(typeof(ITypeVisualizerContext));
            InitializeComponent();
            subjectListView.Columns.Add(string.Empty);
            idHeader = subjectListView.Columns.Add(nameof(EnvironmentSubjectStateMetadata.Id));
            propertyGrid.Enabled = false;
            propertyGrid.Site = new EditorSite(this);
        }

        /// <summary>
        /// Gets the operator that emits the subject events entered in the control.
        /// </summary>
        public EnvironmentSubjectState Source { get; }

        /// <summary>
        /// Adds the specified subject to the list of active subjects, if no subject with the
        /// same identifier is already in the list.
        /// </summary>
        /// <param name="metadata">The state of the subject to add.</param>
        public void AddSubject(EnvironmentSubjectStateEntry metadata)
        {
            if (subjectListView.Items.ContainsKey(metadata.Id))
            {
                return;
            }

            var item = subjectListView.Items.Add(metadata.Id, subjectListView.Items.Count.ToString(), 0);
            metadata.Type = EnvironmentSubjectChangeType.Exit;
            item.SubItems.Add(metadata.Id);
            item.Tag = metadata;
            idHeader.AutoResize(ColumnHeaderAutoResizeStyle.ColumnContent);
        }

        /// <summary>
        /// Removes the subject with the specified identifier from the list of active subjects.
        /// </summary>
        /// <param name="id">The unique identifier of the subject to remove.</param>
        public void RemoveSubject(string id)
        {
            subjectListView.Items.RemoveByKey(id);
            for (int i = 0; i < subjectListView.Items.Count; i++)
            {
                subjectListView.Items[i].Text = i.ToString();
            }
        }

        private bool ValidateSubject(EnvironmentSubjectStateEntry metadata)
        {
            if (metadata.ReferenceWeight <= 0)
            {
                MessageBox.Show(
                    $"Reference weight must be specified before adding or removing subjects.",
                    ((Bonsai.INamedElement)Source).Name);
                return false;
            }

            if (metadata.Weight <= 0)
            {
                MessageBox.Show(
                    $"A valid weight must be specified when adding or removing subjects.",
                    ((Bonsai.INamedElement)Source).Name);
                return false;
            }

            return true;
        }

        private bool ValidateEnvironment(EnvironmentStateType? environmentState)
        {
            if (environmentState.HasValue && environmentState != EnvironmentStateType.Maintenance)
            {
                MessageBox.Show(
                    $"Any changes to the list of active subjects must be made during maintenance mode.",
                    ((Bonsai.INamedElement)Source).Name);
                return false;
            }

            return true;
        }

        private void RefreshViewState(ViewState view)
        {
            viewState = view;
            switch (viewState)
            {
                case ViewState.Adding:
                case ViewState.Removing:
                    addState = AddState.OK;
                    removeState = RemoveState.Cancel;
                    subjectListView.Enabled = false;
                    break;
                default:
                    addState = AddState.Add;
                    removeState = RemoveState.Remove;
                    subjectListView.Enabled = true;
                    propertyGrid.SelectedObject = null;
                    break;
            }

            addButton.Text = addState.ToString();
            removeButton.Text = removeState.ToString();
            propertyGrid.Enabled = !subjectListView.Enabled;
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            if (viewState == ViewState.Browse)
            {
                if (!ValidateEnvironment(Source.EnvironmentState)) return;
                var metadata = new EnvironmentSubjectStateEntry { Type = EnvironmentSubjectChangeType.Enter };
                propertyGrid.SelectedObject = metadata;
                RefreshViewState(ViewState.Adding);
            }
            else if (viewState == ViewState.Adding)
            {
                var metadata = (EnvironmentSubjectStateEntry)propertyGrid.SelectedObject;
                if (subjectListView.Items.ContainsKey(metadata.Id))
                {
                    MessageBox.Show(
                        $"A subject with id {metadata.Id} has already been added.",
                        ((Bonsai.INamedElement)Source).Name);
                    return;
                }
                if (!ValidateSubject(metadata)) return;
                Source.OnNext(new EnvironmentSubjectStateMetadata(metadata, EnvironmentSubjectChangeType.Enter));
                RefreshViewState(ViewState.Browse);
            }
            else if (viewState == ViewState.Removing)
            {
                var metadata = (EnvironmentSubjectStateEntry)propertyGrid.SelectedObject;
                if (!subjectListView.Items.ContainsKey(metadata.Id))
                {
                    MessageBox.Show(
                        $"A subject with id {metadata.Id} has not been added yet.",
                        ((Bonsai.INamedElement)Source).Name);
                    return;
                }
                if (!ValidateSubject(metadata)) return;
                Source.OnNext(new EnvironmentSubjectStateMetadata(metadata, EnvironmentSubjectChangeType.Exit));

                for (int i = 0; i < subjectListView.Items.Count; i++)
                {
                    subjectListView.Items[i].Text = i.ToString();
                }
                RefreshViewState(ViewState.Browse);
            }
            addButton.Text = addState.ToString();
        }

        private void removeButton_Click(object sender, EventArgs e)
        {
            if (viewState == ViewState.Browse)
            {
                var selectedItem = subjectListView.SelectedItems.OfType<ListViewItem>().FirstOrDefault();
                if (selectedItem != null && ValidateEnvironment(Source.EnvironmentState))
                {
                    var metadata = (EnvironmentSubjectStateEntry)selectedItem.Tag;
                    propertyGrid.SelectedObject = new EnvironmentSubjectStateEntry
                    {
                        Id = metadata.Id,
                        Type = metadata.Type,
                        ReferenceWeight = metadata.ReferenceWeight,
                        Weight = 0
                    };
                    RefreshViewState(ViewState.Removing);
                }
            }
            else
            {
                RefreshViewState(ViewState.Browse);
            }
        }

        private void subjectListView_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (addState == AddState.OK) return;
            var selectedSubjects = subjectListView
                .SelectedItems
                .OfType<ListViewItem>()
                .Select(item => item.Tag)
                .ToArray();
            propertyGrid.SelectedObjects = selectedSubjects;
        }

        class EditorSite : ISite
        {
            readonly EnvironmentSubjectStateControl owner;

            public EditorSite(EnvironmentSubjectStateControl control)
            {
                owner = control;
            }

            public IComponent Component => null;

            public IContainer Container => null;

            public bool DesignMode => false;

            public string Name { get; set; }

            public object GetService(Type serviceType)
            {
                if (serviceType == typeof(ITypeVisualizerContext))
                {
                    return owner.visualizerContext;
                }

                return owner.serviceProvider.GetService(serviceType);
            }
        }

        enum AddState
        {
            Add,
            OK,
        }

        enum RemoveState
        {
            Remove,
            Cancel,
        }

        enum ViewState
        {
            Browse,
            Adding,
            Removing
        }
    }
}
