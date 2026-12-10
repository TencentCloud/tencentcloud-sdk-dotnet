/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class ConversationContent : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>文本内容</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Text")]
        public string Text{ get; set; }

        /// <summary>
        /// <p>内容类型, text：文本,image：图片,file：文件,custom_variables：自定义输入参数信息,widget_action：widget动作信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>自定义参数数据</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomParamList")]
        public string[] CustomParamList{ get; set; }

        /// <summary>
        /// <p>自定义参数数据</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomParams")]
        public string[] CustomParams{ get; set; }

        /// <summary>
        /// <p>自定义变量数据</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomVariablesData")]
        public string CustomVariablesData{ get; set; }

        /// <summary>
        /// <p>企业表单</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnterpriseCharts")]
        public string EnterpriseCharts{ get; set; }

        /// <summary>
        /// <p>文件信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("File")]
        public ConversationFileInfo File{ get; set; }

        /// <summary>
        /// <p>MCP-APP调用信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("McpApp")]
        public ConversationMcpApp McpApp{ get; set; }

        /// <summary>
        /// <p>选项卡列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OptionCardList")]
        public string[] OptionCardList{ get; set; }

        /// <summary>
        /// <p>选项卡列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OptionCards")]
        public string[] OptionCards{ get; set; }

        /// <summary>
        /// <p>选项卡模式 枚举值: 0-OPTION_MODE_SINGLE(单选), 1-OPTION_MODE_MULTI(多选)</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OptionMode")]
        public long? OptionMode{ get; set; }

        /// <summary>
        /// <p>问卷信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Questionnaire")]
        public ConversationQuestionnaire Questionnaire{ get; set; }

        /// <summary>
        /// <p>引用角标信息列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuoteInfoList")]
        public ConversationQuoteInfo[] QuoteInfoList{ get; set; }

        /// <summary>
        /// <p>引用角标信息列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuoteInfos")]
        public ConversationQuoteInfo[] QuoteInfos{ get; set; }

        /// <summary>
        /// <p>参考来源列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReferenceList")]
        public ConversationReference[] ReferenceList{ get; set; }

        /// <summary>
        /// <p>参考来源列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("References")]
        public ConversationReference[] References{ get; set; }

        /// <summary>
        /// <p>关联记录 ID</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RelatedRecordId")]
        public string RelatedRecordId{ get; set; }

        /// <summary>
        /// <p>智能体任务列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskList")]
        public ConversationAgentTask[] TaskList{ get; set; }

        /// <summary>
        /// <p>智能体任务列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tasks")]
        public ConversationAgentTask[] Tasks{ get; set; }

        /// <summary>
        /// <p>Widget 信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Widget")]
        public ConversationWidget Widget{ get; set; }

        /// <summary>
        /// <p>Widget 动作信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WidgetAction")]
        public ConversationWidgetAction WidgetAction{ get; set; }

        /// <summary>
        /// <p>工作流输入参数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkflowInput")]
        public string WorkflowInput{ get; set; }

        /// <summary>
        /// <p>安全输入组件</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecureInput")]
        public ConversationSecureInput SecureInput{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Text", this.Text);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamArraySimple(map, prefix + "CustomParamList.", this.CustomParamList);
            this.SetParamArraySimple(map, prefix + "CustomParams.", this.CustomParams);
            this.SetParamSimple(map, prefix + "CustomVariablesData", this.CustomVariablesData);
            this.SetParamSimple(map, prefix + "EnterpriseCharts", this.EnterpriseCharts);
            this.SetParamObj(map, prefix + "File.", this.File);
            this.SetParamObj(map, prefix + "McpApp.", this.McpApp);
            this.SetParamArraySimple(map, prefix + "OptionCardList.", this.OptionCardList);
            this.SetParamArraySimple(map, prefix + "OptionCards.", this.OptionCards);
            this.SetParamSimple(map, prefix + "OptionMode", this.OptionMode);
            this.SetParamObj(map, prefix + "Questionnaire.", this.Questionnaire);
            this.SetParamArrayObj(map, prefix + "QuoteInfoList.", this.QuoteInfoList);
            this.SetParamArrayObj(map, prefix + "QuoteInfos.", this.QuoteInfos);
            this.SetParamArrayObj(map, prefix + "ReferenceList.", this.ReferenceList);
            this.SetParamArrayObj(map, prefix + "References.", this.References);
            this.SetParamSimple(map, prefix + "RelatedRecordId", this.RelatedRecordId);
            this.SetParamArrayObj(map, prefix + "TaskList.", this.TaskList);
            this.SetParamArrayObj(map, prefix + "Tasks.", this.Tasks);
            this.SetParamObj(map, prefix + "Widget.", this.Widget);
            this.SetParamObj(map, prefix + "WidgetAction.", this.WidgetAction);
            this.SetParamSimple(map, prefix + "WorkflowInput", this.WorkflowInput);
            this.SetParamObj(map, prefix + "SecureInput.", this.SecureInput);
        }
    }
}

