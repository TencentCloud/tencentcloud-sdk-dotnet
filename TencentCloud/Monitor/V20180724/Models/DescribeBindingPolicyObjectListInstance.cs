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

namespace TencentCloud.Monitor.V20180724.Models
{
    using System.Collections.Generic;

    public class DescribeBindingPolicyObjectListInstance : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>对象唯一id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UniqueId")]
        public string UniqueId{ get; set; }

        /// <summary>
        /// <p>表示对象实例的维度集合，jsonObj字符串</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Dimensions")]
        public string Dimensions{ get; set; }

        /// <summary>
        /// <p>对象是否被屏蔽，0表示未屏蔽，1表示被屏蔽</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsShielded")]
        public long? IsShielded{ get; set; }

        /// <summary>
        /// <p>对象所在的地域</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "UniqueId", this.UniqueId);
            this.SetParamSimple(map, prefix + "Dimensions", this.Dimensions);
            this.SetParamSimple(map, prefix + "IsShielded", this.IsShielded);
            this.SetParamSimple(map, prefix + "Region", this.Region);
        }
    }
}

