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

namespace TencentCloud.Ags.V20250920.Models
{
    using System.Collections.Generic;

    public class WAAConfiguration : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>自定义waa镜像ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageId")]
        public string ImageId{ get; set; }

        /// <summary>
        /// <p>WAA 沙箱的桌面分辨率配置，单位为像素。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Resolution")]
        public Resolution Resolution{ get; set; }

        /// <summary>
        /// <p>WAA 沙箱实例的一次性初始化脚本，在实例交付前执行。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InitScript")]
        public InitScript InitScript{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ImageId", this.ImageId);
            this.SetParamObj(map, prefix + "Resolution.", this.Resolution);
            this.SetParamObj(map, prefix + "InitScript.", this.InitScript);
        }
    }
}

