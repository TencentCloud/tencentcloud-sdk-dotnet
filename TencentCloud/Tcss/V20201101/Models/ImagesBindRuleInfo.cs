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

    public class ImagesBindRuleInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 镜像id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageId")]
        public string ImageId{ get; set; }

        /// <summary>
        /// 镜像名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageName")]
        public string ImageName{ get; set; }

        /// <summary>
        /// 关联容器数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContainerCnt")]
        public long? ContainerCnt{ get; set; }

        /// <summary>
        /// 绑定规则id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleId")]
        public string RuleId{ get; set; }

        /// <summary>
        /// 规则名字
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleName")]
        public string RuleName{ get; set; }

        /// <summary>
        /// 镜像大小
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageSize")]
        public long? ImageSize{ get; set; }

        /// <summary>
        /// 最近扫描时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanTime")]
        public string ScanTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ImageId", this.ImageId);
            this.SetParamSimple(map, prefix + "ImageName", this.ImageName);
            this.SetParamSimple(map, prefix + "ContainerCnt", this.ContainerCnt);
            this.SetParamSimple(map, prefix + "RuleId", this.RuleId);
            this.SetParamSimple(map, prefix + "RuleName", this.RuleName);
            this.SetParamSimple(map, prefix + "ImageSize", this.ImageSize);
            this.SetParamSimple(map, prefix + "ScanTime", this.ScanTime);
        }
    }
}

