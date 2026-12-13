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

    public class RocketMQGroupConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>命名空间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Namespace")]
        public string Namespace{ get; set; }

        /// <summary>
        /// <p>消费组名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupName")]
        public string GroupName{ get; set; }

        /// <summary>
        /// <p>是否开启广播消费</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumeBroadcastEnable")]
        public bool? ConsumeBroadcastEnable{ get; set; }

        /// <summary>
        /// <p>是否开启消费</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumeEnable")]
        public bool? ConsumeEnable{ get; set; }

        /// <summary>
        /// <p>备注信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// <p>协议类型，支持以下枚举值<br>TCP;<br>HTTP;</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerGroupType")]
        public string ConsumerGroupType{ get; set; }

        /// <summary>
        /// <p>绑定的标签列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagList")]
        public Tag[] TagList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Namespace", this.Namespace);
            this.SetParamSimple(map, prefix + "GroupName", this.GroupName);
            this.SetParamSimple(map, prefix + "ConsumeBroadcastEnable", this.ConsumeBroadcastEnable);
            this.SetParamSimple(map, prefix + "ConsumeEnable", this.ConsumeEnable);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "ConsumerGroupType", this.ConsumerGroupType);
            this.SetParamArrayObj(map, prefix + "TagList.", this.TagList);
        }
    }
}

