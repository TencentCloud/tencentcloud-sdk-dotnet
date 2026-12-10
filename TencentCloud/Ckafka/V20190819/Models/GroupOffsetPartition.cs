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

namespace TencentCloud.Ckafka.V20190819.Models
{
    using System.Collections.Generic;

    public class GroupOffsetPartition : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// topic 的 partitionId
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Partition")]
        public long? Partition{ get; set; }

        /// <summary>
        /// consumer 提交的 offset 位置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// 支持消费者提交消息时，传入 metadata 作为它用，当前一般为空字符串
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Metadata")]
        public string Metadata{ get; set; }

        /// <summary>
        /// 错误码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorCode")]
        public long? ErrorCode{ get; set; }

        /// <summary>
        /// 当前 partition 最新的 offset
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogEndOffset")]
        public long? LogEndOffset{ get; set; }

        /// <summary>
        /// 未消费的消息个数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Lag")]
        public long? Lag{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Partition", this.Partition);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Metadata", this.Metadata);
            this.SetParamSimple(map, prefix + "ErrorCode", this.ErrorCode);
            this.SetParamSimple(map, prefix + "LogEndOffset", this.LogEndOffset);
            this.SetParamSimple(map, prefix + "Lag", this.Lag);
        }
    }
}

