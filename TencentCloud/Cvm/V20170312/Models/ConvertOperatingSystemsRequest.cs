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

namespace TencentCloud.Cvm.V20170312.Models
{
    using System.Collections.Generic;

    public class ConvertOperatingSystemsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 执行操作系统转换的实例 ID。
        /// 可通过 [DescribeInstances](https://cloud.tencent.com/document/api/213/15728) 接口返回值中的`InstanceId`获取。
        /// 仅支持操作系统为 CentOS 7、CentOS 8 的实例执行转换。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceIds")]
        public string[] InstanceIds{ get; set; }

        /// <summary>
        /// 是否最小规模转换。
        /// 默认值：false
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinimalConversion")]
        public bool? MinimalConversion{ get; set; }

        /// <summary>
        /// 是否只预检。
        /// 默认值：false
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DryRun")]
        public bool? DryRun{ get; set; }

        /// <summary>
        /// 转换的目标操作系统类型。仅支持 TencentOS。
        /// 默认值：TencentOS
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetOSType")]
        public string TargetOSType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "InstanceIds.", this.InstanceIds);
            this.SetParamSimple(map, prefix + "MinimalConversion", this.MinimalConversion);
            this.SetParamSimple(map, prefix + "DryRun", this.DryRun);
            this.SetParamSimple(map, prefix + "TargetOSType", this.TargetOSType);
        }
    }
}

