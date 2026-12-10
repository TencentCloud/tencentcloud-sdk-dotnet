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

namespace TencentCloud.Cdwpg.V20201230.Models
{
    using System.Collections.Generic;

    public class InstanceNodeGroup : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 机型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpecName")]
        public string SpecName{ get; set; }

        /// <summary>
        /// 磁盘信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataDisk")]
        public DiskSpecPlus DataDisk{ get; set; }

        /// <summary>
        /// 机器个数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CvmCount")]
        public long? CvmCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SpecName", this.SpecName);
            this.SetParamObj(map, prefix + "DataDisk.", this.DataDisk);
            this.SetParamSimple(map, prefix + "CvmCount", this.CvmCount);
        }
    }
}

