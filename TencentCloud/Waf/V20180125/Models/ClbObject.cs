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

namespace TencentCloud.Waf.V20180125.Models
{
    using System.Collections.Generic;

    public class ClbObject : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>对象ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ObjectId")]
        public string ObjectId{ get; set; }

        /// <summary>
        /// <p>实例ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>实例名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// <p>精准域名列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreciseDomains")]
        public string[] PreciseDomains{ get; set; }

        /// <summary>
        /// <p>WAF功能开关状态，0关闭1开启</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// <p>WAF日志开关状态，0关闭1开启</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClsStatus")]
        public long? ClsStatus{ get; set; }

        /// <summary>
        /// <p>CLB对象对应的虚拟域名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VirtualDomain")]
        public string VirtualDomain{ get; set; }

        /// <summary>
        /// <p>对象名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ObjectName")]
        public string ObjectName{ get; set; }

        /// <summary>
        /// <p>公网地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicIp")]
        public string[] PublicIp{ get; set; }

        /// <summary>
        /// <p>内网地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateIp")]
        public string[] PrivateIp{ get; set; }

        /// <summary>
        /// <p>VPC名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcName")]
        public string VpcName{ get; set; }

        /// <summary>
        /// <p>VPC ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vpc")]
        public string Vpc{ get; set; }

        /// <summary>
        /// <p>waf实例等级，如果未绑定实例为0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceLevel")]
        public long? InstanceLevel{ get; set; }

        /// <summary>
        /// <p>clb投递开关</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PostCLSStatus")]
        public long? PostCLSStatus{ get; set; }

        /// <summary>
        /// <p>kafka投递开关</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PostCKafkaStatus")]
        public long? PostCKafkaStatus{ get; set; }

        /// <summary>
        /// <p>对象类型：CLB:负载均衡器，TSE:云原生网关</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>对象地域<br>对象地域，地域缩写，例如 gz。与 ApRegion 表达同一含义、格式不同</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// 对象所在地域，腾讯云标准地域格式
        /// 参数格式：形如 ap-guangzhou
        /// 与 Region 表达同一含义、格式不同。对象恒为单地域，数组长度恒为 0 或 1
        /// 出参在可识别时填充，无法识别时为空
        /// 枚举值：
        /// ap-guangzhou：广州
        /// ap-shanghai：上海
        /// ap-beijing：北京
        /// ap-chengdu：成都
        /// ap-chongqing：重庆
        /// ap-hongkong：中国香港
        /// ap-nanjing：南京
        /// ap-tianjin：天津
        /// ap-shenzhen：深圳
        /// ap-qingyuan：清远
        /// ap-guangzhou-open：广州Open
        /// ap-shenzhen-fsi：深圳金融
        /// ap-beijing-fsi：北京金融
        /// ap-shanghai-fsi：上海金融
        /// ap-hangzhou-ec：杭州
        /// ap-fuzhou-ec：福州
        /// ap-jinan-ec：济南
        /// ap-wuhan-ec：武汉
        /// ap-changsha-ec：长沙
        /// ap-hefei-ec：合肥
        /// ap-shenyang-ec：沈阳
        /// ap-xian-ec：西安
        /// ap-xibei-ec：西北
        /// ap-shijiazhuang-ec：石家庄
        /// ap-zhengzhou-ec：郑州
        /// ap-qingyuan-xinan：清远信安
        /// ap-shanghai-adc：上海ADC
        /// ap-shanghai-wxp-ops：上海无线城市运营
        /// ap-singapore：新加坡
        /// ap-seoul：首尔
        /// ap-tokyo：东京
        /// ap-osaka：大阪
        /// ap-mumbai：孟买
        /// ap-bangkok：曼谷
        /// ap-jakarta：雅加达
        /// ap-taipei：台北
        /// ap-johorbahru：柔佛巴鲁
        /// eu-frankfurt：法兰克福
        /// eu-moscow：莫斯科
        /// na-ashburn：弗吉尼亚
        /// na-siliconvalley：硅谷
        /// na-toronto：多伦多
        /// sa-saopaulo：圣保罗
        /// me-saudi-arabia：沙特阿拉伯
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApRegion")]
        public string[] ApRegion{ get; set; }

        /// <summary>
        /// <p>代理状态: 0:不开启,1:以XFF的第一个IP地址作为客户端IP,2:以remote_addr作为客户端IP,3:从指定的头部字段获取客户端IP，字段通过IpHeaders字段给出</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Proxy")]
        public ulong? Proxy{ get; set; }

        /// <summary>
        /// <p>指定获取客户端IP的头部字段列表。IsCdn为3时有效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpHeaders")]
        public string[] IpHeaders{ get; set; }

        /// <summary>
        /// <p>bot防护开关</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BotStatus")]
        public long? BotStatus{ get; set; }

        /// <summary>
        /// <p>api防护开关</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiStatus")]
        public long? ApiStatus{ get; set; }

        /// <summary>
        /// <p>LLMWAF开关</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LLMStatus")]
        public long? LLMStatus{ get; set; }

        /// <summary>
        /// <p>对象接入模式，0表示镜像模式，1表示清洗模式，2表示体检模式，默认为清洗模式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ObjectFlowMode")]
        public long? ObjectFlowMode{ get; set; }

        /// <summary>
        /// <p>数值形式的私有网络 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NumericalVpcId")]
        public long? NumericalVpcId{ get; set; }

        /// <summary>
        /// <p>修改时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyTime")]
        public string ModifyTime{ get; set; }

        /// <summary>
        /// <p>创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddTime")]
        public string AddTime{ get; set; }

        /// <summary>
        /// <p>跨账号时，表示成员账号的appid</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberAppId")]
        public ulong? MemberAppId{ get; set; }

        /// <summary>
        /// <p>跨账号时，表示成员账号的uin</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberUin")]
        public string MemberUin{ get; set; }

        /// <summary>
        /// <p>跨账号时，表示成员账号的昵称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberNickName")]
        public string MemberNickName{ get; set; }

        /// <summary>
        /// <p>标签信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagInfos")]
        public TagInfo[] TagInfos{ get; set; }

        /// <summary>
        /// <p>精准域名信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreciseDomainDetails")]
        public DomainInfo[] PreciseDomainDetails{ get; set; }

        /// <summary>
        /// <p>waf接入状态</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WafAccessStatus")]
        public long? WafAccessStatus{ get; set; }

        /// <summary>
        /// <p>备注</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Note")]
        public string Note{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ObjectId", this.ObjectId);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamArraySimple(map, prefix + "PreciseDomains.", this.PreciseDomains);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "ClsStatus", this.ClsStatus);
            this.SetParamSimple(map, prefix + "VirtualDomain", this.VirtualDomain);
            this.SetParamSimple(map, prefix + "ObjectName", this.ObjectName);
            this.SetParamArraySimple(map, prefix + "PublicIp.", this.PublicIp);
            this.SetParamArraySimple(map, prefix + "PrivateIp.", this.PrivateIp);
            this.SetParamSimple(map, prefix + "VpcName", this.VpcName);
            this.SetParamSimple(map, prefix + "Vpc", this.Vpc);
            this.SetParamSimple(map, prefix + "InstanceLevel", this.InstanceLevel);
            this.SetParamSimple(map, prefix + "PostCLSStatus", this.PostCLSStatus);
            this.SetParamSimple(map, prefix + "PostCKafkaStatus", this.PostCKafkaStatus);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamArraySimple(map, prefix + "ApRegion.", this.ApRegion);
            this.SetParamSimple(map, prefix + "Proxy", this.Proxy);
            this.SetParamArraySimple(map, prefix + "IpHeaders.", this.IpHeaders);
            this.SetParamSimple(map, prefix + "BotStatus", this.BotStatus);
            this.SetParamSimple(map, prefix + "ApiStatus", this.ApiStatus);
            this.SetParamSimple(map, prefix + "LLMStatus", this.LLMStatus);
            this.SetParamSimple(map, prefix + "ObjectFlowMode", this.ObjectFlowMode);
            this.SetParamSimple(map, prefix + "NumericalVpcId", this.NumericalVpcId);
            this.SetParamSimple(map, prefix + "ModifyTime", this.ModifyTime);
            this.SetParamSimple(map, prefix + "AddTime", this.AddTime);
            this.SetParamSimple(map, prefix + "MemberAppId", this.MemberAppId);
            this.SetParamSimple(map, prefix + "MemberUin", this.MemberUin);
            this.SetParamSimple(map, prefix + "MemberNickName", this.MemberNickName);
            this.SetParamArrayObj(map, prefix + "TagInfos.", this.TagInfos);
            this.SetParamArrayObj(map, prefix + "PreciseDomainDetails.", this.PreciseDomainDetails);
            this.SetParamSimple(map, prefix + "WafAccessStatus", this.WafAccessStatus);
            this.SetParamSimple(map, prefix + "Note", this.Note);
        }
    }
}

