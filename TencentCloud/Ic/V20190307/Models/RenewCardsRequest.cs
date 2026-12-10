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

namespace TencentCloud.Ic.V20190307.Models
{
    using System.Collections.Generic;

    public class RenewCardsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 应用ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sdkappid")]
        public ulong? Sdkappid{ get; set; }

        /// <summary>
        /// 续费的iccid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Iccids")]
        public string[] Iccids{ get; set; }

        /// <summary>
        /// 续费的周期（单位：月）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RenewNum")]
        public ulong? RenewNum{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Sdkappid", this.Sdkappid);
            this.SetParamArraySimple(map, prefix + "Iccids.", this.Iccids);
            this.SetParamSimple(map, prefix + "RenewNum", this.RenewNum);
        }
    }
}

