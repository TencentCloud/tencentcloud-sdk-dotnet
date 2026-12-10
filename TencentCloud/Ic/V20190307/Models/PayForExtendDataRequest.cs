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

    public class PayForExtendDataRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 卡片ICCID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Iccid")]
        public string Iccid{ get; set; }

        /// <summary>
        /// 套外流量,单位MB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtentData")]
        public ulong? ExtentData{ get; set; }

        /// <summary>
        /// 应用ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sdkappid")]
        public ulong? Sdkappid{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Iccid", this.Iccid);
            this.SetParamSimple(map, prefix + "ExtentData", this.ExtentData);
            this.SetParamSimple(map, prefix + "Sdkappid", this.Sdkappid);
        }
    }
}

