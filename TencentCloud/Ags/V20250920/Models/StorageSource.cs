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

    public class StorageSource : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>对象存储桶配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cos")]
        public CosStorageSource Cos{ get; set; }

        /// <summary>
        /// <p>镜像卷配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Image")]
        public ImageStorageSource Image{ get; set; }

        /// <summary>
        /// <p>文件存储配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cfs")]
        public CfsStorageSource Cfs{ get; set; }

        /// <summary>
        /// <p>AgentBucket 存储配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentBucket")]
        public AgentBucketStorageSource AgentBucket{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Cos.", this.Cos);
            this.SetParamObj(map, prefix + "Image.", this.Image);
            this.SetParamObj(map, prefix + "Cfs.", this.Cfs);
            this.SetParamObj(map, prefix + "AgentBucket.", this.AgentBucket);
        }
    }
}

