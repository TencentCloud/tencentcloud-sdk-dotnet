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

    public class DescribeRocketMQMsgTraceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>集群id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// <p>命名空间，4.x 通用集群命名空间固定为: tdmq_default</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvironmentId")]
        public string EnvironmentId{ get; set; }

        /// <summary>
        /// <p>主题，rocketmq查询死信时值为groupId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicName")]
        public string TopicName{ get; set; }

        /// <summary>
        /// <p>消息id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MsgId")]
        public string MsgId{ get; set; }

        /// <summary>
        /// <p>消费组、订阅</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupName")]
        public string GroupName{ get; set; }

        /// <summary>
        /// <p>查询死信时该值为true</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryDLQMsg")]
        [System.Obsolete]
        public bool? QueryDLQMsg{ get; set; }

        /// <summary>
        /// <p>查询死信时该值为true</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryDeadLetterMessage")]
        public string QueryDeadLetterMessage{ get; set; }

        /// <summary>
        /// <p>是否在查询延迟消息的轨迹</p><p>枚举值：</p><ul><li>true： 查询延迟消息轨迹</li><li>false： 查询非延迟消息轨迹</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryDelayMessage")]
        public bool? QueryDelayMessage{ get; set; }

        /// <summary>
        /// <p>是否为重试消息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryRetryMessage")]
        public bool? QueryRetryMessage{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "EnvironmentId", this.EnvironmentId);
            this.SetParamSimple(map, prefix + "TopicName", this.TopicName);
            this.SetParamSimple(map, prefix + "MsgId", this.MsgId);
            this.SetParamSimple(map, prefix + "GroupName", this.GroupName);
            this.SetParamSimple(map, prefix + "QueryDLQMsg", this.QueryDLQMsg);
            this.SetParamSimple(map, prefix + "QueryDeadLetterMessage", this.QueryDeadLetterMessage);
            this.SetParamSimple(map, prefix + "QueryDelayMessage", this.QueryDelayMessage);
            this.SetParamSimple(map, prefix + "QueryRetryMessage", this.QueryRetryMessage);
        }
    }
}

