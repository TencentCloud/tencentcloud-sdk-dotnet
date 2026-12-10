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

namespace TencentCloud.Cls.V20201016.Models
{
    using System.Collections.Generic;

    public class DescribeKafkaConsumerResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Kafka协议消费是否打开</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public bool? Status{ get; set; }

        /// <summary>
        /// <p>KafkaConsumer 消费时使用的Topic参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicID")]
        public string TopicID{ get; set; }

        /// <summary>
        /// <p>压缩方式[0:NONE；2:SNAPPY；3:LZ4]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Compression")]
        public long? Compression{ get; set; }

        /// <summary>
        /// <p>kafka协议消费数据格式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerContent")]
        public KafkaConsumerContent ConsumerContent{ get; set; }

        /// <summary>
        /// <p>是否开启投递服务日志。1：关闭，2：开启。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasServicesLog")]
        public ulong? HasServicesLog{ get; set; }

        /// <summary>
        /// <p>外网消费开关。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableInternetConsume")]
        public bool? EnableInternetConsume{ get; set; }

        /// <summary>
        /// <p>内网消费开关。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableIntranetConsume")]
        public bool? EnableIntranetConsume{ get; set; }

        /// <summary>
        /// <p>消费范围类型，0:最新，1:历史+最新</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScopeType")]
        public ulong? ScopeType{ get; set; }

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
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "TopicID", this.TopicID);
            this.SetParamSimple(map, prefix + "Compression", this.Compression);
            this.SetParamObj(map, prefix + "ConsumerContent.", this.ConsumerContent);
            this.SetParamSimple(map, prefix + "HasServicesLog", this.HasServicesLog);
            this.SetParamSimple(map, prefix + "EnableInternetConsume", this.EnableInternetConsume);
            this.SetParamSimple(map, prefix + "EnableIntranetConsume", this.EnableIntranetConsume);
            this.SetParamSimple(map, prefix + "ScopeType", this.ScopeType);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

