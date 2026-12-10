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

namespace TencentCloud.Tcb.V20180608.Models
{
    using System.Collections.Generic;

    public class StaticStorageInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>静态CDN域名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StaticDomain")]
        public string StaticDomain{ get; set; }

        /// <summary>
        /// <p>静态CDN默认文件夹，当前为根目录</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultDirName")]
        public string DefaultDirName{ get; set; }

        /// <summary>
        /// <p>资源状态(process/online/offline/init)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>cos所属区域</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// <p>bucket信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Bucket")]
        public string Bucket{ get; set; }

        /// <summary>
        /// <p>到期时间（秒级时间戳）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessExpire")]
        public long? AccessExpire{ get; set; }

        /// <summary>
        /// <p>外部存储。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalStorage")]
        public ExternalStorage ExternalStorage{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StaticDomain", this.StaticDomain);
            this.SetParamSimple(map, prefix + "DefaultDirName", this.DefaultDirName);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "Bucket", this.Bucket);
            this.SetParamSimple(map, prefix + "AccessExpire", this.AccessExpire);
            this.SetParamObj(map, prefix + "ExternalStorage.", this.ExternalStorage);
        }
    }
}

