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

namespace TencentCloud.Tcss.V20201101.Models
{
    using System.Collections.Generic;

    public class RenewImageAuthorizeStateRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 是否全部未授权镜像
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllImages")]
        public bool? AllImages{ get; set; }

        /// <summary>
        /// 镜像ids
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageIds")]
        public string[] ImageIds{ get; set; }

        /// <summary>
        /// 是否授权后自动扫描
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedScan")]
        public bool? NeedScan{ get; set; }

        /// <summary>
        /// 扫描类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanType")]
        public string[] ScanType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AllImages", this.AllImages);
            this.SetParamArraySimple(map, prefix + "ImageIds.", this.ImageIds);
            this.SetParamSimple(map, prefix + "NeedScan", this.NeedScan);
            this.SetParamArraySimple(map, prefix + "ScanType.", this.ScanType);
        }
    }
}

