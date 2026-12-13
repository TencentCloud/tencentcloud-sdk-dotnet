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

namespace TencentCloud.Tdmq.V20200217.Models
{
    using System.Collections.Generic;

    public class ExportRocketMQMessageDetailRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>集群id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// <p>应用命名空间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvironmentId")]
        public string EnvironmentId{ get; set; }

        /// <summary>
        /// <p>Topic名称<br>如果是死信消息 isDlqMsg=true</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicName")]
        public string TopicName{ get; set; }

        /// <summary>
        /// <p>消息id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MsgId")]
        public string MsgId{ get; set; }

        /// <summary>
        /// <p>是否包含消息体</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IncludeMsgBody")]
        public bool? IncludeMsgBody{ get; set; }

        /// <summary>
        /// <p>是否死信消息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeadLetterMsg")]
        public bool? DeadLetterMsg{ get; set; }

        /// <summary>
        /// <p>是否为重试消息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryRetryMessage")]
        public bool? QueryRetryMessage{ get; set; }

        /// <summary>
        /// <p>导出重试消息时，对应的消费组名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public string GroupId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "EnvironmentId", this.EnvironmentId);
            this.SetParamSimple(map, prefix + "TopicName", this.TopicName);
            this.SetParamSimple(map, prefix + "MsgId", this.MsgId);
            this.SetParamSimple(map, prefix + "IncludeMsgBody", this.IncludeMsgBody);
            this.SetParamSimple(map, prefix + "DeadLetterMsg", this.DeadLetterMsg);
            this.SetParamSimple(map, prefix + "QueryRetryMessage", this.QueryRetryMessage);
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
        }
    }
}

