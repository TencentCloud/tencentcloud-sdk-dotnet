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

    public class NamespaceInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 命名空间名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Namespace")]
        public string Namespace{ get; set; }

        /// <summary>
        /// 包含仓库数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegistryCnt")]
        public long? RegistryCnt{ get; set; }

        /// <summary>
        /// 包含镜像数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageCnt")]
        public long? ImageCnt{ get; set; }

        /// <summary>
        /// 包含风险镜像数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskImageCnt")]
        public long? RiskImageCnt{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Namespace", this.Namespace);
            this.SetParamSimple(map, prefix + "RegistryCnt", this.RegistryCnt);
            this.SetParamSimple(map, prefix + "ImageCnt", this.ImageCnt);
            this.SetParamSimple(map, prefix + "RiskImageCnt", this.RiskImageCnt);
        }
    }
}

