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

namespace TencentCloud.Trocket.V20230308.Models
{
    using System.Collections.Generic;

    public class SendMessageRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 腾讯云 RocketMQ 实例 ID，从 [DescribeFusionInstanceList](https://cloud.tencent.com/document/api/1493/106745) 接口或控制台获得。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 主题名称，从 [DescribeTopicList](https://cloud.tencent.com/document/api/1493/96030) 接口返回的 [TopicItem](https://cloud.tencent.com/document/api/1493/96031#TopicItem) 或控制台获得。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Topic")]
        public string Topic{ get; set; }

        /// <summary>
        /// <p>消息内容</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MsgBody")]
        public string MsgBody{ get; set; }

        /// <summary>
        /// <p>消息Key</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MsgKey")]
        public string MsgKey{ get; set; }

        /// <summary>
        /// <p>消息Tag</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MsgTag")]
        public string MsgTag{ get; set; }

        /// <summary>
        /// <p>轻量主题</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LiteTopic")]
        public string LiteTopic{ get; set; }

        /// <summary>
        /// <p>指定队列优先级</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Priority")]
        public long? Priority{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Topic", this.Topic);
            this.SetParamSimple(map, prefix + "MsgBody", this.MsgBody);
            this.SetParamSimple(map, prefix + "MsgKey", this.MsgKey);
            this.SetParamSimple(map, prefix + "MsgTag", this.MsgTag);
            this.SetParamSimple(map, prefix + "LiteTopic", this.LiteTopic);
            this.SetParamSimple(map, prefix + "Priority", this.Priority);
        }
    }
}

