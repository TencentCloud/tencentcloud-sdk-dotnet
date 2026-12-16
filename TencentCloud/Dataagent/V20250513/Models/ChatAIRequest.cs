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

namespace TencentCloud.Dataagent.V20250513.Models
{
    using System.Collections.Generic;

    public class ChatAIRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>会话ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionId")]
        public string SessionId{ get; set; }

        /// <summary>
        /// <p>实例ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>问题内容</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Question")]
        public string Question{ get; set; }

        /// <summary>
        /// <p>上下文</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Context")]
        public string Context{ get; set; }

        /// <summary>
        /// <p>模型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Model")]
        public string Model{ get; set; }

        /// <summary>
        /// <p>是否深度思考</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeepThinking")]
        public bool? DeepThinking{ get; set; }

        /// <summary>
        /// <p>数据源id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataSourceIds")]
        public string[] DataSourceIds{ get; set; }

        /// <summary>
        /// <p>agent类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentType")]
        public string AgentType{ get; set; }

        /// <summary>
        /// <p>需要重新生成答案的记录ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OldRecordId")]
        public string OldRecordId{ get; set; }

        /// <summary>
        /// <p>知识库id列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KnowledgeBaseIds")]
        public string[] KnowledgeBaseIds{ get; set; }

        /// <summary>
        /// <p>版本信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ArchVersion")]
        public string ArchVersion{ get; set; }

        /// <summary>
        /// <p>新增。提交幂等键：前端生成并持久化，断线重试必须保持原值；不填时后台自动生成，但重试将无法命中幂等（可能重复提交）。冲突时后台返回 409</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientRequestId")]
        public string ClientRequestId{ get; set; }

        /// <summary>
        /// <p>队列操作</p><p>枚举值：</p><ul><li>submit： 默认，发消息/运行中自动入队</li><li>run_now： 立即执行排队消息</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Operation")]
        public string Operation{ get; set; }

        /// <summary>
        /// <p>目标排队消息 ID，run_now 必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueueId")]
        public string QueueId{ get; set; }

        /// <summary>
        /// <p>立即执行幂等键，重试保持不变，run_now 必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CommandId")]
        public string CommandId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SessionId", this.SessionId);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Question", this.Question);
            this.SetParamSimple(map, prefix + "Context", this.Context);
            this.SetParamSimple(map, prefix + "Model", this.Model);
            this.SetParamSimple(map, prefix + "DeepThinking", this.DeepThinking);
            this.SetParamArraySimple(map, prefix + "DataSourceIds.", this.DataSourceIds);
            this.SetParamSimple(map, prefix + "AgentType", this.AgentType);
            this.SetParamSimple(map, prefix + "OldRecordId", this.OldRecordId);
            this.SetParamArraySimple(map, prefix + "KnowledgeBaseIds.", this.KnowledgeBaseIds);
            this.SetParamSimple(map, prefix + "ArchVersion", this.ArchVersion);
            this.SetParamSimple(map, prefix + "ClientRequestId", this.ClientRequestId);
            this.SetParamSimple(map, prefix + "Operation", this.Operation);
            this.SetParamSimple(map, prefix + "QueueId", this.QueueId);
            this.SetParamSimple(map, prefix + "CommandId", this.CommandId);
        }
    }
}

