using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TTHelper
{
    public class TurnAction
    {
        public TurnActionenum action { get; set; }
        public SubAction? sub_action { get; set; }
        public Target target { get; set; }
        public TemTem action_taker { get; set; }
        public Technique technique { get; set; }
        public TemTem target_TemTem { get; set; }
        public TurnAction()
        {
            target = Target.none;
        }

        public bool needsTarget()
        {
            return ((int)this.action <= 4 && (this.technique.target_type != Technique.TargetType.All && this.technique.target_type != Technique.TargetType.AllOtherTemtem
                && this.technique.target_type != Technique.TargetType.Self)) || this.action == TurnActionenum.item;
        }

        public string actionormovename()
        {
            return this.technique != null ? this.technique.name : this.action.ToString();
        }

        public override string ToString()
        {
            return action_taker?.name + " - " + actionormovename() + " " + sub_action?.ToString() + " " + (target.ToString()) + target_TemTem?.name;
        }

        public enum TurnActionenum
        {
            move1 = 1,
            move2 = 2,
            move3 = 3,
            move4 = 4,
            swap = 5,
            wait = 6,
            run = 8,
            item = 7,
        }

        public static SubAction CardFromWildAction(WildTemConfig.Action sub)
        {
            switch (sub)
            {
                case WildTemConfig.Action.capturecommon:
                    return SubAction.temcard;
                case WildTemConfig.Action.capturerare:
                    return SubAction.temcardplus;
                case WildTemConfig.Action.capturerareplus:
                    return SubAction.temcardplusplus;
                case WildTemConfig.Action.capturerareplusplus:
                    return SubAction.temcardplusplus;
            }
            return SubAction.temcard;
        }

        public enum SubAction
        {
            temcard = 0,
            temcardplus = 1,
            temcardplusplus = 2,
            temcardsaipark = 8,
            swap3=2,
            swap4=3,
            swap5=4,
            swap6=5
        }

        public enum Target
        {
            none = 0,
            enemy_left = 1,
            enemy_right = 2,
            self_left = 3,
            self_right =4,
            enemy_doesnt_matter = 10
        }

    }
}
