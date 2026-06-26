using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace POE
{
    public class MessageTemplateSelector : DataTemplateSelector
    {
        public DataTemplate UserTemplate { get; set; }
        public DataTemplate BotTemplate { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            if (item is POE.ChatMessage message)
            {
                if (message.IsUserMessage)
                    return UserTemplate;
                else
                    return BotTemplate;
            }
            return base.SelectTemplate(item, container);
        }
    }
}