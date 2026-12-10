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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class GpuImageDriverSpec : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>镜像ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageId")]
        public string ImageId{ get; set; }

        /// <summary>
        /// <p>驱动名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DriverName")]
        public string DriverName{ get; set; }

        /// <summary>
        /// <p>驱动版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DriverVersion")]
        public string DriverVersion{ get; set; }

        /// <summary>
        /// <p>CUDA名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CUDAName")]
        public string CUDAName{ get; set; }

        /// <summary>
        /// <p>CUDA版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CUDAVersion")]
        public string CUDAVersion{ get; set; }

        /// <summary>
        /// <p>CUDNN名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CUDNNName")]
        public string CUDNNName{ get; set; }

        /// <summary>
        /// <p>CUDNN版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CUDNNVersion")]
        public string CUDNNVersion{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ImageId", this.ImageId);
            this.SetParamSimple(map, prefix + "DriverName", this.DriverName);
            this.SetParamSimple(map, prefix + "DriverVersion", this.DriverVersion);
            this.SetParamSimple(map, prefix + "CUDAName", this.CUDAName);
            this.SetParamSimple(map, prefix + "CUDAVersion", this.CUDAVersion);
            this.SetParamSimple(map, prefix + "CUDNNName", this.CUDNNName);
            this.SetParamSimple(map, prefix + "CUDNNVersion", this.CUDNNVersion);
        }
    }
}

