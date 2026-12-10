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

namespace TencentCloud.Weilingwith.V20230427.Models
{
    using System.Collections.Generic;

    public class CreateDeviceFailed : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 产品id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductId")]
        public long? ProductId{ get; set; }

        /// <summary>
        /// 父设备wid，不为空表示导入自设备
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParentWID")]
        public string ParentWID{ get; set; }

        /// <summary>
        /// 失败原因
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Reason")]
        public string Reason{ get; set; }

        /// <summary>
        /// 设备sn序列号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SN")]
        public string SN{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProductId", this.ProductId);
            this.SetParamSimple(map, prefix + "ParentWID", this.ParentWID);
            this.SetParamSimple(map, prefix + "Reason", this.Reason);
            this.SetParamSimple(map, prefix + "SN", this.SN);
        }
    }
}

