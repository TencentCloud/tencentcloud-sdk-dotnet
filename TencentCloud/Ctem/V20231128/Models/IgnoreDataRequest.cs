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

namespace TencentCloud.Ctem.V20231128.Models
{
    using System.Collections.Generic;

    public class IgnoreDataRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// ID列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ids")]
        public long?[] Ids{ get; set; }

        /// <summary>
        /// 模块，包括：enterprise：企业架构，domain：主域名，sub_domain：子域名，asset：IP资产，port：端口服务，http：HTTP资产，vul：漏洞信息，app：APP，wechat_applet：微信小程序，wechat_official_account：微信公众号，github：Github信息泄露，manage：管理后台暴露，config：目录爆破，dark_web：暗网泄露，net_disk：文库网盘泄露，supply_chain：供应链，weak_password：弱口令，sensitive_info：敏感信息泄露
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Module")]
        public string Module{ get; set; }

        /// <summary>
        /// 企业ID列表，可多选
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomerIdList")]
        public long?[] CustomerIdList{ get; set; }

        /// <summary>
        /// 是否聚合数据
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAggregation")]
        public bool? IsAggregation{ get; set; }

        /// <summary>
        /// 是否显示被忽略的数据
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ignored")]
        public bool? Ignored{ get; set; }

        /// <summary>
        /// 是否忽略全部
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAffectOther")]
        public bool? IsAffectOther{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "Ids.", this.Ids);
            this.SetParamSimple(map, prefix + "Module", this.Module);
            this.SetParamArraySimple(map, prefix + "CustomerIdList.", this.CustomerIdList);
            this.SetParamSimple(map, prefix + "IsAggregation", this.IsAggregation);
            this.SetParamSimple(map, prefix + "Ignored", this.Ignored);
            this.SetParamSimple(map, prefix + "IsAffectOther", this.IsAffectOther);
        }
    }
}

