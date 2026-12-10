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

    public class ConversationMessageExtraInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>智能体图标</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentIcon")]
        public string AgentIcon{ get; set; }

        /// <summary>
        /// <p>智能体名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentName")]
        public string AgentName{ get; set; }

        /// <summary>
        /// <p>消息处理耗时</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Elapsed")]
        public string Elapsed{ get; set; }

        /// <summary>
        /// <p>父消息 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParentMessageId")]
        public string ParentMessageId{ get; set; }

        /// <summary>
        /// <p>关联记录 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RelatedRecordId")]
        public string RelatedRecordId{ get; set; }

        /// <summary>
        /// <p>消息处理开始时间戳（毫秒）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// <p>工具图标</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToolIcon")]
        public string ToolIcon{ get; set; }

        /// <summary>
        /// <p>工具名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToolName")]
        public string ToolName{ get; set; }

        /// <summary>
        /// <p>Trace ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TraceId")]
        public string TraceId{ get; set; }

        /// <summary>
        /// <p>是否可以反馈</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CanFeedback")]
        public bool? CanFeedback{ get; set; }

        /// <summary>
        /// <p>是否可以点赞点踩</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CanRate")]
        public bool? CanRate{ get; set; }

        /// <summary>
        /// <p>命令执行信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CommandExecutionInfo")]
        public CommandExecutionInfo[] CommandExecutionInfo{ get; set; }

        /// <summary>
        /// <p>消息处理开始时间戳（毫秒）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// <p>是否已读</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasRead")]
        public bool? HasRead{ get; set; }

        /// <summary>
        /// <p>是否大模型生成</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsModelGenerated")]
        public bool? IsModelGenerated{ get; set; }

        /// <summary>
        /// <p>是否是子 Agent 的消息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSubAgent")]
        public bool? IsSubAgent{ get; set; }

        /// <summary>
        /// <p>是否是 Agent Team 模式下的 teammate 成员</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsTeammate")]
        public bool? IsTeammate{ get; set; }

        /// <summary>
        /// <p>用户反馈标签列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReasonList")]
        public string[] ReasonList{ get; set; }

        /// <summary>
        /// <p>回复方式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReplyMethod")]
        public long? ReplyMethod{ get; set; }

        /// <summary>
        /// <p>用户打分</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Score")]
        public long? Score{ get; set; }

        /// <summary>
        /// <p>子 Agent 运行 Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubAgentRunId")]
        public string SubAgentRunId{ get; set; }

        /// <summary>
        /// <p>子 Agent 线程 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubAgentThreadId")]
        public string SubAgentThreadId{ get; set; }

        /// <summary>
        /// <p>Agent Team 模式下的 teammate 名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TeammateName")]
        public string TeammateName{ get; set; }

        /// <summary>
        /// <p>工作流节点名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkflowNodeName")]
        public string WorkflowNodeName{ get; set; }

        /// <summary>
        /// <p>工具描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToolDescription")]
        public string ToolDescription{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AgentIcon", this.AgentIcon);
            this.SetParamSimple(map, prefix + "AgentName", this.AgentName);
            this.SetParamSimple(map, prefix + "Elapsed", this.Elapsed);
            this.SetParamSimple(map, prefix + "ParentMessageId", this.ParentMessageId);
            this.SetParamSimple(map, prefix + "RelatedRecordId", this.RelatedRecordId);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "ToolIcon", this.ToolIcon);
            this.SetParamSimple(map, prefix + "ToolName", this.ToolName);
            this.SetParamSimple(map, prefix + "TraceId", this.TraceId);
            this.SetParamSimple(map, prefix + "CanFeedback", this.CanFeedback);
            this.SetParamSimple(map, prefix + "CanRate", this.CanRate);
            this.SetParamArrayObj(map, prefix + "CommandExecutionInfo.", this.CommandExecutionInfo);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "HasRead", this.HasRead);
            this.SetParamSimple(map, prefix + "IsModelGenerated", this.IsModelGenerated);
            this.SetParamSimple(map, prefix + "IsSubAgent", this.IsSubAgent);
            this.SetParamSimple(map, prefix + "IsTeammate", this.IsTeammate);
            this.SetParamArraySimple(map, prefix + "ReasonList.", this.ReasonList);
            this.SetParamSimple(map, prefix + "ReplyMethod", this.ReplyMethod);
            this.SetParamSimple(map, prefix + "Score", this.Score);
            this.SetParamSimple(map, prefix + "SubAgentRunId", this.SubAgentRunId);
            this.SetParamSimple(map, prefix + "SubAgentThreadId", this.SubAgentThreadId);
            this.SetParamSimple(map, prefix + "TeammateName", this.TeammateName);
            this.SetParamSimple(map, prefix + "WorkflowNodeName", this.WorkflowNodeName);
            this.SetParamSimple(map, prefix + "ToolDescription", this.ToolDescription);
        }
    }
}

