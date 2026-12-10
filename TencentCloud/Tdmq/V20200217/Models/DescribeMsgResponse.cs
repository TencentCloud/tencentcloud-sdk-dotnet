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

    public class DescribeMsgResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 消息属性。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Properties")]
        public string Properties{ get; set; }

        /// <summary>
        /// 消息体。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Body")]
        public string Body{ get; set; }

        /// <summary>
        /// 批次ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BatchId")]
        public string BatchId{ get; set; }

        /// <summary>
        /// 生产时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProduceTime")]
        public string ProduceTime{ get; set; }

        /// <summary>
        /// 消息ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MsgId")]
        public string MsgId{ get; set; }

        /// <summary>
        /// 生产者名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProducerName")]
        public string ProducerName{ get; set; }

        /// <summary>
        /// 消息 key
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Key")]
        public string Key{ get; set; }

        /// <summary>
        /// 消息的元数据信息
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Metadata")]
        public string Metadata{ get; set; }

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
            this.SetParamSimple(map, prefix + "Properties", this.Properties);
            this.SetParamSimple(map, prefix + "Body", this.Body);
            this.SetParamSimple(map, prefix + "BatchId", this.BatchId);
            this.SetParamSimple(map, prefix + "ProduceTime", this.ProduceTime);
            this.SetParamSimple(map, prefix + "MsgId", this.MsgId);
            this.SetParamSimple(map, prefix + "ProducerName", this.ProducerName);
            this.SetParamSimple(map, prefix + "Key", this.Key);
            this.SetParamSimple(map, prefix + "Metadata", this.Metadata);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

