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

namespace TencentCloud.Lke.V20231130.Models
{
    using System.Collections.Generic;

    public class MsgRecord : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>内容</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Content")]
        public string Content{ get; set; }

        /// <summary>
        /// <p>当前记录所对应的 Session ID</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionId")]
        public string SessionId{ get; set; }

        /// <summary>
        /// <p>记录ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecordId")]
        public string RecordId{ get; set; }

        /// <summary>
        /// <p>关联记录ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RelatedRecordId")]
        public string RelatedRecordId{ get; set; }

        /// <summary>
        /// <p>是否来自自己</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsFromSelf")]
        public bool? IsFromSelf{ get; set; }

        /// <summary>
        /// <p>发送者名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FromName")]
        public string FromName{ get; set; }

        /// <summary>
        /// <p>发送者头像</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FromAvatar")]
        public string FromAvatar{ get; set; }

        /// <summary>
        /// <p>时间戳</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timestamp")]
        public string Timestamp{ get; set; }

        /// <summary>
        /// <p>是否已读</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasRead")]
        public bool? HasRead{ get; set; }

        /// <summary>
        /// <p>评价</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Score")]
        public ulong? Score{ get; set; }

        /// <summary>
        /// <p>是否评分</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CanRating")]
        public bool? CanRating{ get; set; }

        /// <summary>
        /// <p>是否展示反馈按钮</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CanFeedback")]
        public bool? CanFeedback{ get; set; }

        /// <summary>
        /// <p>记录类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public ulong? Type{ get; set; }

        /// <summary>
        /// <p>引用来源</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("References")]
        public MsgRecordReference[] References{ get; set; }

        /// <summary>
        /// <p>评价原因</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Reasons")]
        public string[] Reasons{ get; set; }

        /// <summary>
        /// <p>是否大模型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsLlmGenerated")]
        public bool? IsLlmGenerated{ get; set; }

        /// <summary>
        /// <p>图片链接，可公有读</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageUrls")]
        public string[] ImageUrls{ get; set; }

        /// <summary>
        /// <p>当次 token 统计信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TokenStat")]
        public TokenStat TokenStat{ get; set; }

        /// <summary>
        /// <p>回复方式<br>1:大模型直接回复;<br>2:保守回复, 未知问题回复;<br>3:拒答问题回复;<br>4:敏感回复;<br>5:问答对直接回复, 已采纳问答对优先回复;<br>6:欢迎语回复;<br>7:并发超限回复;<br>8:全局干预知识;<br>9:任务流程过程回复, 当历史记录中 task_flow.type = 0 时, 为大模型回复;<br>10:任务流程答案回复;<br>11:搜索引擎回复;<br>12:知识润色后回复;<br>13:图片理解回复;<br>14:实时文档回复;</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReplyMethod")]
        public ulong? ReplyMethod{ get; set; }

        /// <summary>
        /// <p>选项卡, 用于多轮对话</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OptionCards")]
        public string[] OptionCards{ get; set; }

        /// <summary>
        /// <p>任务信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskFlow")]
        public TaskFlowInfo TaskFlow{ get; set; }

        /// <summary>
        /// <p>用户传入的文件信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileInfos")]
        public FileInfo[] FileInfos{ get; set; }

        /// <summary>
        /// <p>参考来源引用位置信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuoteInfos")]
        public QuoteInfo[] QuoteInfos{ get; set; }

        /// <summary>
        /// <p>Agent的思考过程信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentThought")]
        public AgentThought AgentThought{ get; set; }

        /// <summary>
        /// <p>扩展信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtraInfo")]
        public ExtraInfo ExtraInfo{ get; set; }

        /// <summary>
        /// <p>工作流信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkFlow")]
        public WorkflowInfo WorkFlow{ get; set; }

        /// <summary>
        /// <p>Widget信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Widgets")]
        public Widget[] Widgets{ get; set; }

        /// <summary>
        /// <p>Widget动作信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WidgetAction")]
        public WidgetAction WidgetAction{ get; set; }

        /// <summary>
        /// <p>音频信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Audios")]
        public Audio[] Audios{ get; set; }

        /// <summary>
        /// <p>标识选项卡为单选还是双选</p><p>枚举值：</p><ul><li>0： 单选</li><li>1： 双选</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OptionMode")]
        public long? OptionMode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Content", this.Content);
            this.SetParamSimple(map, prefix + "SessionId", this.SessionId);
            this.SetParamSimple(map, prefix + "RecordId", this.RecordId);
            this.SetParamSimple(map, prefix + "RelatedRecordId", this.RelatedRecordId);
            this.SetParamSimple(map, prefix + "IsFromSelf", this.IsFromSelf);
            this.SetParamSimple(map, prefix + "FromName", this.FromName);
            this.SetParamSimple(map, prefix + "FromAvatar", this.FromAvatar);
            this.SetParamSimple(map, prefix + "Timestamp", this.Timestamp);
            this.SetParamSimple(map, prefix + "HasRead", this.HasRead);
            this.SetParamSimple(map, prefix + "Score", this.Score);
            this.SetParamSimple(map, prefix + "CanRating", this.CanRating);
            this.SetParamSimple(map, prefix + "CanFeedback", this.CanFeedback);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamArrayObj(map, prefix + "References.", this.References);
            this.SetParamArraySimple(map, prefix + "Reasons.", this.Reasons);
            this.SetParamSimple(map, prefix + "IsLlmGenerated", this.IsLlmGenerated);
            this.SetParamArraySimple(map, prefix + "ImageUrls.", this.ImageUrls);
            this.SetParamObj(map, prefix + "TokenStat.", this.TokenStat);
            this.SetParamSimple(map, prefix + "ReplyMethod", this.ReplyMethod);
            this.SetParamArraySimple(map, prefix + "OptionCards.", this.OptionCards);
            this.SetParamObj(map, prefix + "TaskFlow.", this.TaskFlow);
            this.SetParamArrayObj(map, prefix + "FileInfos.", this.FileInfos);
            this.SetParamArrayObj(map, prefix + "QuoteInfos.", this.QuoteInfos);
            this.SetParamObj(map, prefix + "AgentThought.", this.AgentThought);
            this.SetParamObj(map, prefix + "ExtraInfo.", this.ExtraInfo);
            this.SetParamObj(map, prefix + "WorkFlow.", this.WorkFlow);
            this.SetParamArrayObj(map, prefix + "Widgets.", this.Widgets);
            this.SetParamObj(map, prefix + "WidgetAction.", this.WidgetAction);
            this.SetParamArrayObj(map, prefix + "Audios.", this.Audios);
            this.SetParamSimple(map, prefix + "OptionMode", this.OptionMode);
        }
    }
}

