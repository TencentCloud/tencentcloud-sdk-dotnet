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

namespace TencentCloud.Tcbr.V20220217.Models
{
    using System.Collections.Generic;

    public class DescribeCloudRunServersRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 环境Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvId")]
        public string EnvId{ get; set; }

        /// <summary>
        /// 默认为9， 最大为30
        /// 不传或传0时 取默认9
        /// 大于30时取30
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public long? PageSize{ get; set; }

        /// <summary>
        /// 不传或传0时 会默认为1
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageNum")]
        public long? PageNum{ get; set; }

        /// <summary>
        /// 服务名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServerName")]
        public string ServerName{ get; set; }

        /// <summary>
        /// 服务类型：function | container
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServerType")]
        public string ServerType{ get; set; }

        /// <summary>
        /// vpcId
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EnvId", this.EnvId);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamSimple(map, prefix + "PageNum", this.PageNum);
            this.SetParamSimple(map, prefix + "ServerName", this.ServerName);
            this.SetParamSimple(map, prefix + "ServerType", this.ServerType);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
        }
    }
}

