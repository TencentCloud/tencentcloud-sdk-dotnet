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

    public class RocketMQClusterRecentStats : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Topic数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicNum")]
        public ulong? TopicNum{ get; set; }

        /// <summary>
        /// 消息生产数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProducedMsgNum")]
        public ulong? ProducedMsgNum{ get; set; }

        /// <summary>
        /// 消息消费数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumedMsgNum")]
        public ulong? ConsumedMsgNum{ get; set; }

        /// <summary>
        /// 消息堆积数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccumulativeMsgNum")]
        public ulong? AccumulativeMsgNum{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TopicNum", this.TopicNum);
            this.SetParamSimple(map, prefix + "ProducedMsgNum", this.ProducedMsgNum);
            this.SetParamSimple(map, prefix + "ConsumedMsgNum", this.ConsumedMsgNum);
            this.SetParamSimple(map, prefix + "AccumulativeMsgNum", this.AccumulativeMsgNum);
        }
    }
}

