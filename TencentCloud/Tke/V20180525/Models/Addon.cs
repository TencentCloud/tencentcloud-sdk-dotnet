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

namespace TencentCloud.Tke.V20180525.Models
{
    using System.Collections.Generic;

    public class Addon : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// addon名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddonName")]
        public string AddonName{ get; set; }

        /// <summary>
        /// addon的版本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddonVersion")]
        public string AddonVersion{ get; set; }

        /// <summary>
        /// addon的参数，是一个json格式的base64转码后的字符串
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RawValues")]
        public string RawValues{ get; set; }

        /// <summary>
        /// addon的状态：
        /// - Installing：安装中
        /// - Upgrading：升级中
        /// - Terminating：删除中
        /// - Succeeded：安装/升级成功
        /// - InstallFailed：安装失败
        /// - UpgradFailed：升级失败
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Phase")]
        public string Phase{ get; set; }

        /// <summary>
        /// addon失败的原因
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Reason")]
        public string Reason{ get; set; }

        /// <summary>
        /// addon的创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AddonName", this.AddonName);
            this.SetParamSimple(map, prefix + "AddonVersion", this.AddonVersion);
            this.SetParamSimple(map, prefix + "RawValues", this.RawValues);
            this.SetParamSimple(map, prefix + "Phase", this.Phase);
            this.SetParamSimple(map, prefix + "Reason", this.Reason);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
        }
    }
}

