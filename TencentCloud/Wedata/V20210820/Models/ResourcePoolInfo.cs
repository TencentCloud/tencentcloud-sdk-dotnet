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

namespace TencentCloud.Wedata.V20210820.Models
{
    using System.Collections.Generic;

    public class ResourcePoolInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 资源池id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourcePools")]
        public string[] ResourcePools{ get; set; }

        /// <summary>
        /// 存储空间大小，单位 MB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageSize")]
        public long? StorageSize{ get; set; }

        /// <summary>
        /// 存储文件数大小
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageFileNum")]
        public long? StorageFileNum{ get; set; }

        /// <summary>
        /// 集群id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// 存储类型，0 代表HDFS，1 代表OZONE
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageType")]
        public string StorageType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "ResourcePools.", this.ResourcePools);
            this.SetParamSimple(map, prefix + "StorageSize", this.StorageSize);
            this.SetParamSimple(map, prefix + "StorageFileNum", this.StorageFileNum);
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "StorageType", this.StorageType);
        }
    }
}

