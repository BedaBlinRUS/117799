using System;

namespace restoran
{
    internal class ObjectParameter
    {
        private string v;
        private int? version;
        private Type type;
        private byte[] definition;
        private string diagramname;

        public ObjectParameter(string v, int? version)
        {
            this.v = v;
            this.version = version;
        }

        public ObjectParameter(string v, Type type)
        {
            this.v = v;
            this.type = type;
        }

        public ObjectParameter(string v, byte[] definition)
        {
            this.v = v;
            this.definition = definition;
        }

        public ObjectParameter(string v, string diagramname)
        {
            this.v = v;
            this.diagramname = diagramname;
        }
    }
}