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

namespace TencentCloud.Cfs.V20190719.Models
{
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using TencentCloud.Common;

    public class DownloadAccessCertRequest : AbstractModel
    {
        
        /// <summary>
        /// <p>访问凭证ID</p>
        /// </summary>
        [JsonProperty("CertId")]
        public string CertId{ get; set; }

        /// <summary>
        /// <p>凭证读写类型。其中，通用凭证控制仅支持下载读写凭证，配置 RO 下载将不生效，文件后缀为.pem；Turbo凭证支持下载读写凭证、只读凭证，文件后缀.key。</p><p>枚举值：</p><ul><li>RO： 只读凭证，仅Turbo系列文件系统支持，通用系列文件凭证配置后不生效。</li><li>RW： 读写凭证。</li></ul><p>默认值：RW</p>
        /// </summary>
        [JsonProperty("AccessMode")]
        public string AccessMode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CertId", this.CertId);
            this.SetParamSimple(map, prefix + "AccessMode", this.AccessMode);
        }
    }
}

