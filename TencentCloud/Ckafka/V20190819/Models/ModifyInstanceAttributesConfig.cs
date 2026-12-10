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

    public class ModifyInstanceAttributesConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>自动创建 true 表示开启，false 表示不开启</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoCreateTopicEnable")]
        public bool? AutoCreateTopicEnable{ get; set; }

        /// <summary>
        /// <p>新创建主题的默认分区数,如果AutoCreateTopicEnable设置为true没有设置该值时，默认设置为3</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultNumPartitions")]
        public long? DefaultNumPartitions{ get; set; }

        /// <summary>
        /// <p>新创建主题的默认副本数</p><p>如果AutoCreateTopicEnable设置为true时，该值必须大于0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultReplicationFactor")]
        public long? DefaultReplicationFactor{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AutoCreateTopicEnable", this.AutoCreateTopicEnable);
            this.SetParamSimple(map, prefix + "DefaultNumPartitions", this.DefaultNumPartitions);
            this.SetParamSimple(map, prefix + "DefaultReplicationFactor", this.DefaultReplicationFactor);
        }
    }
}

