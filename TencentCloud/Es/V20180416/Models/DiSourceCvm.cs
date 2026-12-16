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

namespace TencentCloud.Es.V20180416.Models
{
    using System.Collections.Generic;

    public class DiSourceCvm : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>数据源所属vpc id，创建后不允许修改</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// <p>cvm列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CvmIds")]
        public string[] CvmIds{ get; set; }

        /// <summary>
        /// <p>采集路径列表，支持通配符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogPaths")]
        public string[] LogPaths{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamArraySimple(map, prefix + "CvmIds.", this.CvmIds);
            this.SetParamArraySimple(map, prefix + "LogPaths.", this.LogPaths);
        }
    }
}

