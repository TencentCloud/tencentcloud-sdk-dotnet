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

    public class DescribeRocketMQMsgResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>消息体</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Body")]
        public string Body{ get; set; }

        /// <summary>
        /// <p>详情参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Properties")]
        public string Properties{ get; set; }

        /// <summary>
        /// <p>生产时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProduceTime")]
        public string ProduceTime{ get; set; }

        /// <summary>
        /// <p>消息id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MsgId")]
        public string MsgId{ get; set; }

        /// <summary>
        /// <p>生产者地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProducerAddr")]
        public string ProducerAddr{ get; set; }

        /// <summary>
        /// <p>消费组消费情况列表</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MessageTracks")]
        public RocketMQMessageTrack[] MessageTracks{ get; set; }

        /// <summary>
        /// <p>详情页展示的topic名称</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShowTopicName")]
        public string ShowTopicName{ get; set; }

        /// <summary>
        /// <p>消费组消费情况列表总数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MessageTracksCount")]
        public long? MessageTracksCount{ get; set; }

        /// <summary>
        /// <p>同 UniqKey/MsgId 命中的其它消息列表（不含主消息本身）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DuplicateMessages")]
        public DuplicateMsgItem[] DuplicateMessages{ get; set; }

        /// <summary>
        /// <p>同 UniqKey/MsgId 命中的其它消息总条数，为 0 时表示没有重复消息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DuplicateMessagesCount")]
        public long? DuplicateMessagesCount{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Body", this.Body);
            this.SetParamSimple(map, prefix + "Properties", this.Properties);
            this.SetParamSimple(map, prefix + "ProduceTime", this.ProduceTime);
            this.SetParamSimple(map, prefix + "MsgId", this.MsgId);
            this.SetParamSimple(map, prefix + "ProducerAddr", this.ProducerAddr);
            this.SetParamArrayObj(map, prefix + "MessageTracks.", this.MessageTracks);
            this.SetParamSimple(map, prefix + "ShowTopicName", this.ShowTopicName);
            this.SetParamSimple(map, prefix + "MessageTracksCount", this.MessageTracksCount);
            this.SetParamArrayObj(map, prefix + "DuplicateMessages.", this.DuplicateMessages);
            this.SetParamSimple(map, prefix + "DuplicateMessagesCount", this.DuplicateMessagesCount);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

