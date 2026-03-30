using ModestTree;
using UnityEngine;
using Zenject;

namespace Core.Zenject
{
    public class PhotonZenAutoInjecter : MonoBehaviour
    {
        [SerializeField]
        private ContainerSources _containerSource = ContainerSources.SearchHierarchy;

        [SerializeField]
        private AutoInjectOrder _injectOrder = AutoInjectOrder.Start;

        private bool _hasInjected;

        public ContainerSources ContainerSource
        {
            get => _containerSource;
            set => _containerSource = value;
        }

        // Make sure they don't cause injection to happen twice
        [Inject]
        public void Construct()
        {
            if (!_hasInjected)
                throw Assert.CreateException(
                    "ZenAutoInjecter was injected!  Do not use ZenAutoInjecter for objects that are instantiated through zenject or which exist in the initial scene hierarchy");
        }

        private void Awake()
        {
            if (_injectOrder == AutoInjectOrder.Awake)
            {
                _hasInjected = true;
                LookupContainer().InjectGameObject(gameObject);
            }
        }

        public void Start()
        {
            if (_injectOrder == AutoInjectOrder.Start)
            {
                _hasInjected = true;
                LookupContainer().InjectGameObject(gameObject);
            }
        }

        private DiContainer LookupContainer()
        {
            if (_containerSource == ContainerSources.ProjectContext) return ProjectContext.Instance.Container;

            if (_containerSource == ContainerSources.SceneContext) return GetContainerForCurrentScene();

            Assert.IsEqual(_containerSource, ContainerSources.SearchHierarchy);

            var parentContext = transform.GetComponentInParent<Context>();

            if (parentContext != null) return parentContext.Container;

            return GetContainerForCurrentScene();
        }

        private DiContainer GetContainerForCurrentScene()
        {
            return ProjectContext.Instance.Container.Resolve<SceneContextRegistry>()
                .GetContainerForScene(gameObject.scene);
        }


        public enum AutoInjectOrder
        {
            Awake,
            Start,
            Custom
        }

        public enum ContainerSources
        {
            SceneContext,
            ProjectContext,
            SearchHierarchy
        }
    }
}