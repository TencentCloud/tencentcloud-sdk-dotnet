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

namespace TencentCloud.Iotexplorer.V20190423.Models
{
    using System.Collections.Generic;

    public class ActivateTWeCallLicenseRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>微信通话(TWeCall)激活码规格：0-体验套餐；1-基础版；3-高级版；5-纯音频</p><p>枚举值：</p><ul><li>0： 体验套餐</li><li>1： 基础版</li><li>2： 高级版</li><li>5： 纯音频</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PkgType")]
        public long? PkgType{ get; set; }

        /// <summary>
        /// <p>参数已弃用，不用传参</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MiniProgramAppId")]
        [System.Obsolete]
        public string MiniProgramAppId{ get; set; }

        /// <summary>
        /// <p>待激活的微信通话服务设备列表。每一个Sn必须是在平台创建的产品ID_设备名称的组合</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceList")]
        public TWeCallInfo[] DeviceList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PkgType", this.PkgType);
            this.SetParamSimple(map, prefix + "MiniProgramAppId", this.MiniProgramAppId);
            this.SetParamArrayObj(map, prefix + "DeviceList.", this.DeviceList);
        }
    }
}

