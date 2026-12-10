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

namespace TencentCloud.Bmeip.V20180625.Models
{
    using System.Collections.Generic;

    public class UnbindHostedRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 托管机器实例ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// Eip实例ID，可通过DescribeBmEip 接口返回字段中的 eipId获取。Eip和EipId参数必须要填写一个。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EipId")]
        public string EipId{ get; set; }

        /// <summary>
        /// 弹性IP。Eip和EipId参数必须要填写一个。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Eip")]
        public string Eip{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "EipId", this.EipId);
            this.SetParamSimple(map, prefix + "Eip", this.Eip);
        }
    }
}

