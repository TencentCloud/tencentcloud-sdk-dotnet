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

namespace TencentCloud.Ecm.V20190719.Models
{
    using System.Collections.Generic;

    public class ModifyAddressAttributeRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// ECM 地域
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EcmRegion")]
        public string EcmRegion{ get; set; }

        /// <summary>
        /// 标识 EIP 的唯一 ID。EIP 唯一 ID 形如：eip-11112222。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddressId")]
        public string AddressId{ get; set; }

        /// <summary>
        /// 修改后的 EIP 名称。长度上限为20个字符。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddressName")]
        public string AddressName{ get; set; }

        /// <summary>
        /// 设定EIP是否直通，"TRUE"表示直通，"FALSE"表示非直通。注意该参数仅对EIP直通功能可见的用户可以设定。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EipDirectConnection")]
        public string EipDirectConnection{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EcmRegion", this.EcmRegion);
            this.SetParamSimple(map, prefix + "AddressId", this.AddressId);
            this.SetParamSimple(map, prefix + "AddressName", this.AddressName);
            this.SetParamSimple(map, prefix + "EipDirectConnection", this.EipDirectConnection);
        }
    }
}

